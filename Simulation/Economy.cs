using System;
using System.Collections.Generic;

namespace Hills;

internal enum Job { Idle, Approach, Outbound, Fetch, CarryToBend, CarryToMill, Saw, Deliver, Return, Rest }

public sealed class Worker
{
    internal Worker(string name, double x, double z)
    {
        Name = name;
        X = RestX = x;
        Z = RestZ = z;
    }

    public string Name { get; }
    public double X { get; private set; }
    public double Z { get; private set; }
    public string Cargo { get; internal set; } = "";
    public int Destination { get; internal set; } = -1;
    public bool IsWalking => Task is not (Job.Idle or Job.Saw);
    internal Job Task;
    internal double RestX { get; }
    internal double RestZ { get; }
    internal string IdleStatus = "At the sawmill";
    public string Status => Task switch
    {
        Job.Outbound or Job.Fetch => "Fetching timber",
        Job.CarryToBend or Job.CarryToMill when Cargo == "Log" => "Taking log to mill",
        Job.Saw => "Sawing a plank",
        Job.Deliver => $"Delivering to site {Destination + 1}",
        Job.Return when Cargo != "" => "Returning plank",
        Job.Idle => IdleStatus,
        _ => "Returning to mill"
    };

    internal bool Walk(double x, double z)
    {
        const double stride = 2.3 / 60;
        double dx = x - X, dz = z - Z;
        double distance = Math.Sqrt(dx * dx + dz * dz);
        if (distance <= stride)
        {
            X = x;
            Z = z;
            return true;
        }
        X += stride * dx / distance;
        Z += stride * dz / distance;
        return false;
    }
}

/// <summary>One log yields one plank. Goods change hands only at the forest, mill or a building gate.</summary>
public sealed class Economy
{
    public const int Required = 3;
    public bool Supply { get; set; } = true;
    public bool[] Active { get; } = { true, false };
    public int[] Built { get; } = new int[2];
    public int Priority { get; private set; }
    public int Logs { get; private set; }
    public int Planks { get; private set; }
    public int Harvested { get; private set; }
    public int Deliveries { get; private set; }
    readonly Worker[] crew = { new("Marta", 0, 1), new("Liv", -1, 0.7), new("Erik", 0.45, 2.1) };
    public IReadOnlyList<Worker> Workers => crew;

    int sawingTicks;
    int departureDelay;
    double pendingTicks;

    public int Carried(string cargo)
    {
        int count = 0;
        foreach (Worker worker in crew)
            if (worker.Cargo == cargo) count++;
        return count;
    }

    int Remaining(int site) => Active[site] ? Required - Built[site] : 0;

    // A worker heading for timber reserves one unit of demand. Harvested counts
    // every physical unit, including goods returning from a suspended order.
    int UncoveredDemand()
    {
        int needed = Remaining(0) + Remaining(1) - (Harvested - Deliveries);
        foreach (Worker worker in crew)
            if (worker.Task is Job.Outbound or Job.Fetch) needed--;
        return needed;
    }

    int NextSite()
    {
        int first = Remaining(Priority), second = Remaining(1 - Priority);
        foreach (Worker worker in crew)
        {
            if (worker.Destination == Priority) first--;
            else if (worker.Destination != -1) second--;
        }
        return first > 0 ? Priority : second > 0 ? 1 - Priority : -1;
    }

    public void Place(int site) => Active[site] = true;

    public void Prioritize(int site)
    {
        if (Remaining(site) == 0) return;
        Priority = site;
        Recall(1 - site);
    }

    public void Cancel(int site)
    {
        if (Remaining(site) == 0) return;
        Active[site] = false;
        Recall(site);
    }

    void Recall(int site)
    {
        foreach (Worker worker in crew)
        {
            if (worker.Destination != site) continue;
            worker.Destination = -1;
            worker.Task = Job.Return;
        }
    }

    public void Tick(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0 || seconds > int.MaxValue / 60d)
            throw new ArgumentOutOfRangeException(nameof(seconds));
        pendingTicks += seconds * 60;
        int ticks = (int)Math.Floor(pendingTicks + 1e-9);
        pendingTicks -= ticks;
        for (int i = 0; i < ticks; i++)
        {
            if (departureDelay > 0) departureDelay--;
            foreach (Worker worker in crew) Step(worker);
        }
    }

    bool CanUseMill(Worker w)
    {
        if (Planks == 0 && (Logs == 0 || sawingTicks > 0)) return false;
        if (w.X == 0 && w.Z == 1) return true;
        // Let someone already at the counter take the job. Otherwise send just one worker.
        foreach (Worker other in crew)
            if (other.Task == Job.Approach || (other.Task == Job.Idle && other.X == 0 && other.Z == 1))
                return false;
        return true;
    }

    void Assign(Worker w)
    {
        int site = NextSite();
        if (site != -1 && CanUseMill(w))
        {
            if (w.X != 0 || w.Z != 1)
            {
                w.Task = Job.Approach;
                return;
            }
            if (Planks > 0)
            {
                w.Destination = site;
                Planks--;
                w.Cargo = "Plank";
                w.Task = Job.Deliver;
            }
            else
            {
                sawingTicks = 90;
                w.Task = Job.Saw;
            }
        }
        else if (Supply && departureDelay == 0 && UncoveredDemand() > 0)
        {
            departureDelay = 126;
            w.Task = Job.Outbound;
        }
        else if (w.X != w.RestX || w.Z != w.RestZ) w.Task = Job.Rest;
        else
        {
            w.IdleStatus = Remaining(0) + Remaining(1) == 0 ? "No pending orders"
                : !Supply && UncoveredDemand() > 0 ? "Waiting for timber" : "At the sawmill";
        }
    }

    void Step(Worker w)
    {
        switch (w.Task)
        {
            case Job.Idle:
                Assign(w);
                break;
            case Job.Rest:
                if (w.Walk(w.RestX, w.RestZ)) w.Task = Job.Idle;
                break;
            case Job.Outbound:
                if (w.Walk(-3, 2)) w.Task = Job.Fetch;
                break;
            case Job.Fetch:
                if (!w.Walk(-7, 0)) return;
                w.Task = Job.CarryToBend;
                if (Supply && UncoveredDemand() > 0)
                {
                    Harvested++;
                    w.Cargo = "Log";
                }
                break;
            case Job.CarryToBend:
                if (w.Walk(-3, 2)) w.Task = Job.CarryToMill;
                break;
            case Job.Approach:
            case Job.CarryToMill:
            case Job.Return:
                if (!w.Walk(0, 1)) return;
                if (w.Cargo == "Log") Logs++;
                if (w.Cargo == "Plank") Planks++;
                w.Cargo = "";
                w.Task = Job.Idle;
                break;
            case Job.Saw:
                if (--sawingTicks > 0) return;
                Logs--;
                Planks++;
                w.Task = Job.Idle;
                break;
            case Job.Deliver:
                if (!(w.Destination == 0 ? w.Walk(6, -2) : w.Walk(5, 4))) return;
                Built[w.Destination]++;
                Deliveries++;
                w.Destination = -1;
                w.Cargo = "";
                w.Task = Job.Return;
                break;
        }
    }
}

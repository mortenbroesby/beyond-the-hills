using System;

namespace Hills;

/// <summary>One resident serves the highest priority unfinished order. Each log yields one plank.</summary>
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
    public double X { get; private set; }
    public double Z { get; private set; } = 1;
    public string Cargo { get; private set; } = "";

    enum Job { AtMill, Outbound, Fetch, CarryToBend, CarryToMill, Saw, Deliver, Return }
    Job job;
    int destination;
    int sawingTicks;
    double pendingTicks;

    bool NeedsPlank(int site) => Active[site] && Built[site] < Required;
    int NextSite => NeedsPlank(Priority) ? Priority : NeedsPlank(1 - Priority) ? 1 - Priority : -1;

    public bool IsWalking => job is not (Job.AtMill or Job.Saw);

    public string Status => job switch
    {
        Job.Outbound or Job.Fetch => "Fetching timber",
        Job.CarryToBend or Job.CarryToMill when Cargo == "" => "Returning to mill",
        Job.CarryToBend or Job.CarryToMill => "Taking log to mill",
        Job.Saw => "Sawing a plank",
        Job.Deliver => $"Delivering to site {destination + 1}",
        Job.Return when Cargo != "" => "Returning plank",
        Job.Return => "Returning to mill",
        _ when NextSite == -1 => "No pending orders",
        _ when Logs + Planks == 0 && !Supply => "Waiting for timber",
        _ => "At the sawmill"
    };

    public void Place(int site) => Active[site] = true;

    public void Prioritize(int site)
    {
        if (!NeedsPlank(site)) return;
        Priority = site;
        if (job == Job.Deliver && destination != site) job = Job.Return;
    }

    // Installed timber stays on its foundation. A carrier retains custody until back at the mill.
    public void Cancel(int site)
    {
        if (!NeedsPlank(site)) return;
        Active[site] = false;
        if (job == Job.Deliver && destination == site) job = Job.Return;
    }

    public void Tick(double seconds)
    {
        if (!double.IsFinite(seconds) || seconds < 0 || seconds > int.MaxValue / 60d)
            throw new ArgumentOutOfRangeException(nameof(seconds));
        pendingTicks += seconds * 60;
        int ticks = (int)Math.Floor(pendingTicks + 1e-9);
        pendingTicks -= ticks;
        for (int i = 0; i < ticks; i++) Step();
    }

    void Step()
    {
        switch (job)
        {
            case Job.AtMill:
                if (NextSite == -1) return;
                if (Planks > 0)
                {
                    destination = NextSite;
                    Planks--;
                    Cargo = "Plank";
                    job = Job.Deliver;
                }
                else if (Logs > 0)
                {
                    sawingTicks = 90;
                    job = Job.Saw;
                }
                else if (Supply) job = Job.Outbound;
                break;
            case Job.Outbound:
                if (Walk(-3, 2)) job = Job.Fetch;
                break;
            case Job.Fetch:
                if (!Walk(-7, 0)) return;
                if (Supply && NextSite != -1)
                {
                    Harvested++;
                    Cargo = "Log";
                }
                job = Job.CarryToBend;
                break;
            case Job.CarryToBend:
                if (Walk(-3, 2)) job = Job.CarryToMill;
                break;
            case Job.CarryToMill:
            case Job.Return:
                if (!Walk(0, 1)) return;
                if (Cargo == "Log") Logs++;
                if (Cargo == "Plank") Planks++;
                Cargo = "";
                job = Job.AtMill;
                break;
            case Job.Saw:
                if (--sawingTicks > 0) return;
                Logs--;
                Planks++;
                job = Job.AtMill;
                break;
            case Job.Deliver:
                if (!(destination == 0 ? Walk(6, -2) : Walk(5, 4))) return;
                Built[destination]++;
                Deliveries++;
                Cargo = "";
                job = Job.Return;
                break;
        }
    }

    bool Walk(double x, double z)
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

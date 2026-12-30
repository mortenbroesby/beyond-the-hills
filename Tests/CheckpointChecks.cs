using System;
using Hills;

static class CheckpointChecks
{
    static void Check(bool ok,string detail)
    {
        if(!ok) throw new Exception("Settlement checkpoint: "+detail);
    }

    public static void Run()
    {
        foreach(var map in Enum.GetValues<Valley>())
        foreach(var mode in Enum.GetValues<Difficulty>())
        {
            var t=Town.NewValley(7,map,mode);
            Check(SettlementCheckpoint.Accepts(t,true),"opening "+map+" "+mode);
            t.Tick(30);
            Check(SettlementCheckpoint.Accepts(t,false),"running "+map+" "+mode);
        }

        var solo=Town.NewJourney(9);
        Check(SettlementCheckpoint.Accepts(solo,false) && !SettlementCheckpoint.Accepts(solo,true),"solo control");
        Check(!SettlementCheckpoint.Accepts(null,false),"missing town");

        void Reject(Action<Town> damage,string reason)
        {
            var t=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
            Check(SettlementCheckpoint.Accepts(t,true),"founded village");
            damage(t);
            Check(!SettlementCheckpoint.Accepts(t,true),reason);
        }

        var lesson=Town.NewVillage(9,Difficulty.Normal,appointMayor:true);
        var learner=lesson.Workers[0];
        learner.Practice[(int)Gear.Hammer]=2;
        lesson.Workers[1].Practice[(int)Gear.Hammer]=Worker.Trained;
        learner.BuildingTeacher=lesson.Workers[1].Face+1;
        var saved=BreadRouteChecks.Copy(lesson);
        Check(SettlementCheckpoint.Accepts(saved,true) && saved.Workers[0].BuildingTeacher==learner.BuildingTeacher,
            "restore teacher");
        learner.BuildingTeacher=learner.Face+1;
        Check(!SettlementCheckpoint.Accepts(lesson,true),"self teaching");
        learner.BuildingTeacher=Town.FaceSlots+1;
        Check(!SettlementCheckpoint.Accepts(lesson,true),"missing teacher slot");
        learner.BuildingTeacher=lesson.Workers[1].Face+1;
        learner.Practice[(int)Gear.Hammer]=1;
        Check(!SettlementCheckpoint.Accepts(lesson,true),"missing lesson credit");

        Reject(t=>t.Controlled=t.Workers.Count,"missing resident");
        Reject(t=>t.DayTick=-1,"invalid time");
        Reject(t=>t.Discovered=null,"missing terrain");
        Reject(t=>t.Sites[0]=null,"missing hall");
        Reject(t=>t.Sites[0].Facing=9,"invalid bearing");
        Reject(t=>t.Workers[0]=null,"empty worker");
        Reject(t=>t.Workers[0].Task=(Work)999,"unknown job");
        Reject(t=>t.Workers[0].Path.Add(Town.Cells),"path outside map");
        Reject(t=>t.Sites[0].RoomCell=1,"orphaned furniture order");
        var village=Town.NewValley(7,Valley.Meadow,Difficulty.Easy);
        var room=new RoomVisit(village.Sites[0]);
        int planks=village.Available(Good.Plank);
        int cell=0;
        while(cell<room.Cells && !village.OrderPiece(room,cell,Furnishing.Store)) cell++;
        Check(cell<room.Cells,"order hall chest");
        village.Tick(.1f);
        var restored=BreadRouteChecks.Copy(village);
        var hall=restored.Sites[0];
        var worker=restored.RoomBuilder(hall);
        Check(worker?.Cargo==Good.Plank && SettlementCheckpoint.Accepts(restored,false),"carried plank");
        worker.Cargo=Good.None;
        Check(!SettlementCheckpoint.Accepts(restored,false),"missing delivery");
        worker.Cargo=Good.Plank;
        restored.Tick(10);
        Check(hall.Floor[cell]==Furnishing.Store && restored.Available(Good.Plank)==planks-1 &&
            SettlementCheckpoint.Accepts(restored,false),"finish restored order once");
        Console.WriteLine("Passed settlement checkpoint validation.");
    }
}

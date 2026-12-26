namespace Hills
{
    public partial class Town
    {
        public bool SoloJourney;
        public bool SeekingHome => SoloJourney && Sites.Count==0;

        public static Town NewJourney(int seed=0) => new Town(seed);

        // Start without creating any village, even for the first simulation tick.
        Town(int seed)
        {
            SoloJourney=true;
            LayoutSeed=seed;
            Map=Valley.Meadow;
            DayTick=DaySeconds*20/4;
            Workers.Add(new Worker { Name="Runa", Face=Worker.HeroFace, X=0, Z=1 });
            TakeControl(Player);
            OpenDay();
            // Show the open bank on arrival, leaving the far end to discover on foot.
            Reveal(-4,0,20);
            SpaceWorkers(true);
        }

        public string CampIssue(int x,int z)
        {
            if(!SeekingHome) return "A camp already stands";
            if(!CanArrangePack) return "Stop walking to pitch camp";
            if(!YardInBounds(x,z)) return "Choose ground inside the valley";
            if(BuildingDistanceSquared(x,z)>BuildingReachSquared) return "Walk closer to this spot";
            if(RiverStrip(x,z)) return "Move back from the water";
            if(!LevelYard(x,z)) return "Find level ground";
            var runa=Workers[Player];
            if(!ClearYard(x,z,0,Cell(Parent(Fine(runa.X)),Parent(Fine(runa.Z))),out bool blocked))
                return blocked ? "Leave a path to the entrance" : "Choose clear ground beside Runa";
            return "";
        }

        public bool PitchCamp(int x,int z)
        {
            if(CampIssue(x,z)!="") return false;
            RegisterSite(new Site { Kind=Kind.Hall, X=x, Z=z, Suspended=true, Status="Founding camp" });
            MapRevision++;
            return true;
        }

        public bool CanPackCamp => SoloJourney && Sites.Count==1 && CanArrangePack &&
            BuildingDistanceSquared(Sites[0].X,Sites[0].Z)<=BuildingReachSquared;

        public bool PackCamp()
        {
            if(!CanPackCamp) return false;
            // The unfurnished shelter leaves no salvage, rubble or rebuild delay.
            Sites.Clear();
            MapRevision++;
            return true;
        }

        public bool ValidOpening()
        {
            if(!SoloJourney) return Adults>0 && Sites.Count>0 && Sites[0].Kind==Kind.Hall &&
                Sites[0].X==0 && Sites[0].Z==0;
            if(Map!=Valley.Meadow || Mode!=Difficulty.Normal || Workers.Count!=1 || !GuidingHero ||
                Villagers!=0 || Steward!=-1 || Priority!=0 || HaulPriority!=0 || HallReady || PackedSupper ||
                Workers[0].Task!=Work.Manual || Workers[0].SiteIndex!=-1 || Independent || Tool!=PlotKind.Walk ||
                Tutorial!=Lesson.Off || Depth!=0 || Cave.Active) return false;
            if(SeekingHome) return true;
            var camp=Sites[0];
            return Sites.Count==1 && camp.Kind==Kind.Hall && camp.Suspended && camp.Progress==0 &&
                YardInBounds(camp.X,camp.Z) && Known(camp.X,camp.Z) && !RiverStrip(camp.X,camp.Z) &&
                LevelYard(camp.X,camp.Z) && !PlotIn(Yard(camp.X,camp.Z));
        }
    }
}

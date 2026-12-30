using UnityEngine;
using static UnityEngine.Mathf;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        // Turned birch, painted edge and a single serving, centred between the palms.
        internal Mesh SupperDish(Plate plate)
        {
            void Oval(float x,float y,float z,float a,float b,float c,Color tint,float lean=0) =>
                Nodule(new Vector3(x,y,z),new Vector3(a,b,c),tint,lean:lean);
            Oval(0,0,0,.112f,.035f,.1f,Pine);
            Oval(0,.012f,0,.116f,.023f,.104f,Blue);
            Oval(0,.022f,0,.113f,.018f,.101f,Trim);
            Oval(0,.031f,0,.099f,.012f,.087f,Dye(0xc58a4b));
            if(plate==Plate.Bread)
            {
                Oval(0,.066f,0,.105f,.052f,.066f,Dye(0xed962e));
                Oval(0,.066f,.032f,.093f,.043f,.043f,Dye(0xffdd94));
                for(int i=-1;i<=1;i++) Oval(.047f*i,.117f-.006f*Abs(i),0,.009f,.009f,.042f,Trim);
            }
            else if(plate==Plate.Fish || plate==Plate.Smoked)
            {
                var skin=plate==Plate.Fish ? Dye(0x397d89) : Dye(0x9e4225);
                Oval(.016f,.065f,0,.086f,.032f,.04f,skin);
                Oval(.017f,.074f,-.017f,.073f,.018f,.024f,plate==Plate.Fish ? Trim : Gold);
                for(int i=-1;i<=1;i+=2) Oval(-.078f,.062f,i*.014f,.026f,.014f,.016f,skin,i*16);
                Oval(.069f,.086f,-.019f,.007f,.007f,.007f,Iron);
            }
            else if(plate==Plate.Packed)
            {
                Oval(0,.062f,0,.088f,.049f,.073f,Dye(0x52824b));
                Oval(0,.065f,0,.009f,.051f,.077f,Trim);
                Oval(0,.111f,0,.02f,.012f,.01f,Gold);
            }
            else
            {
                for(int i=0;i<9;i++)
                {
                    float r=i<6 ? .061f : .024f;
                    var tint=plate==Plate.Berries ? (i%2==0 ? Dye(0xc22439) : Dye(0x5d3977)) :
                        i%2==0 ? Dye(0xf37c24) : Gold;
                    Oval(r*Sin(i),i<6 ? .056f : .085f,r*Cos(i),.028f,.026f,.027f,tint);
                }
                Oval(.025f,.105f,0,.034f,.009f,.013f,Dye(0x739835),24);
            }
            return Join(plate+" serving");
        }
    }

    public sealed partial class ValleyWorld
    {
        // A receipt has no inventory or lifetime of its own. Sample the saved
        // clock even when paused, on fast-forward and on the first frame back.
        const int ServingTicks=76, ServingStagger=5, ServingGroups=6;
        bool Serving => town.DayTick>=Town.SupperTick &&
            town.DayTick<Town.SupperTick+ServingTicks+(ServingGroups-1)*ServingStagger;
        int MealAge(int face) => town.DayTick-Town.SupperTick-(face%ServingGroups)*ServingStagger;
        static float RaiseDish(int age,bool reduced) => reduced ? 1 :
            SmoothStep(0,1,InverseLerp(0,20,age))*SmoothStep(0,1,InverseLerp(ServingTicks,ServingTicks-16,age));

        readonly Mesh[] servings=new Mesh[(int)Plate.Roots+1];
        readonly MeshRenderer[] childMeals=new MeshRenderer[Town.FaceSlots];
        int previousMealTick=-1;
        float dishGain;

        void PresentDish(ref MeshRenderer dish,Transform parent,Plate food,Vector3 centre,float scale,Material material)
        {
            if(food is Plate.None or Plate.Missed)
            {
                if(dish && dish.enabled) dish.enabled=false;
                return;
            }
            var mesh=servings[(int)food] ??= Keep(new BuildingModel().SupperDish(food));
            if(!dish) dish=Draw("Supper",mesh,material,parent);
            if(!dish.enabled || dish.sharedMaterial!=material || dish.GetComponent<MeshFilter>().sharedMesh!=mesh)
            {
                dish.GetComponent<MeshFilter>().sharedMesh=mesh;
                dish.sharedMaterial=material;
            }
            dish.enabled=true;
            dish.transform.localPosition=centre;
            dish.transform.localScale=Vector3.one*scale;
        }

        // All nearby handoffs in a tick share one wooden tap. A fresh world
        // has no previous sample, so restoring a saved pose never repeats it.
        void DishContact(int age,Vector2 point,Site room=null)
        {
            int elapsed=town.DayTick-previousMealTick;
            if(previousMealTick<0 || elapsed<=0 || elapsed>8 || age<10 || age-elapsed>=10 ||
                !audible || workDelta<=0 || workDelta>LiftTime) return;
            dishGain=Max(dishGain,WorkVolume(point,room));
        }

#if VALLEY_PROOF
        internal int servingSounds;

        internal void CheckDiners(bool served)
        {
            int dishesSeen=0;
            void Inspect(MeshRenderer dish,Plate food)
            {
                bool full=served && food!=Plate.None && food!=Plate.Missed;
                if((dish && dish.enabled && dish.gameObject.activeInHierarchy)!=full ||
                    full && dish.GetComponent<MeshFilter>().sharedMesh!=servings[(int)food])
                    throw new System.Exception("Wrong supper dish for "+food);
                if(full) dishesSeen++;
            }
            foreach(var actor in walkers) Inspect(actor.Dish,actor.Resident.Meals.Latest);
            foreach(var child in town.Children)
            {
                Inspect(childMeals[child.Face],child.Meals.Latest);
                if(served && (!ChildFigure(child.Face) || ChildFigure(child.Face).GetChild(0).gameObject.activeSelf))
                    throw new System.Exception("Expected supper at the doorstep");
            }
            if(served && dishesSeen!=town.LastSupper)
                throw new System.Exception($"Saw {dishesSeen} dishes for {town.LastSupper} diners");
        }

        internal void CheckPorterServing(Worker w)
        {
            var actor=walkers[town.Workers.IndexOf(w)];
            var dish=actor.Dish;
            if(!dish || !dish.enabled || dish.GetComponent<MeshFilter>().sharedMesh!=servings[(int)w.Meals.Latest])
                throw new System.Exception("Missing serving at the cart");
        }

        internal float CheckSupperGrip(Worker w)
        {
            var a=walkers.Find(actor=>actor.Resident==w);
            if(!a.Dish || !a.Dish.enabled) throw new System.Exception("Expected a serving");
            var centre=a.Dish.transform.localPosition;
            for(int i=0;i<2;i++)
                if(Vector3.Distance(a.Model.Palm(i),centre+Vector3.right*((i==0 ? -.11f : .11f)*a.Model.Stature))>.002f)
                    throw new System.Exception($"Dish at {centre} away from palm {a.Model.Palm(i)}");
            return centre.y;
        }
#endif
        void FinishSupperFrame()
        {
            previousMealTick=town.DayTick;
            if(dishGain<=0) return;
            if(!contact) contact=Keep(WoodContact(false));
            WorkSource().PlayOneShot(contact,.32f*dishGain);
            dishGain=0;
#if VALLEY_PROOF
            servingSounds++;
#endif
        }

        bool CollectMeal(Walker actor,Worker w,bool reduced,ref Vector3 feed)
        {
            var food=w.Meals.Latest;
            int age=MealAge(w.Face);
            if(food==Plate.None || age<0 || age>=ServingTicks || w.Adventurer)
            {
                if(actor.Dish && actor.Dish.enabled) actor.Dish.enabled=false;
                return false;
            }
            bool free=(w.Task is Work.Idle or Work.Standby or Work.Rest) && w.Cargo==Good.None && w.HammerPickup==0 &&
                !actor.Solid.enabled && !actor.Bundle.enabled && (actor.Food==null || !actor.Food.Frame.enabled);
            float size=actor.Model.Stature;
            float lift=RaiseDish(age,reduced);
            var centre=free ? new Vector3(0,.435f+.25f*lift,.235f-.018f*lift) :
                new Vector3(-.174f,.46f,-.062f);
            if(free) feed=new Vector3(food==Plate.Missed ? .176f : .11f,centre.y,centre.z);
            PresentDish(ref actor.Dish,actor.Body.transform,food,centre*size,(free ? 1 : .68f)*size,figureWood);
            if(food!=Plate.Missed) DishContact(age,actor.Previous);
            return free;
        }

        void ChildSupper(Child child,Transform body,RoomVisit room)
        {
            int age=MealAge(child.Face);
            var food=child.Meals.Latest;
            bool collecting=food!=Plate.None && age>=0 && age<ServingTicks;
            var toy=body.GetChild(0).gameObject;
            if(toy.activeSelf==collecting) toy.SetActive(!collecting);
            ref var dish=ref childMeals[child.Face];
            PresentDish(ref dish,body,collecting ? food : Plate.None,new Vector3(.11f,.327f,-.108f),.61f,
                room==null ? figureWood : indoorChild);
            if(collecting && food!=Plate.Missed)
                DishContact(age,new Vector2(body.position.x,-body.position.z),room?.House);
        }
    }
}

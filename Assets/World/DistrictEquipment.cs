using UnityEngine;

namespace Hills
{
    internal sealed partial class BuildingModel
    {
        void StreetLantern()
        {
            // Hang the light below the crossarm, clear of the two porcelain pins.
            Beam(new Vector3(0,1.58f,0),new Vector3(0,1.94f,-.37f),.05f,Iron);
            Block(0,1.94f,-.26f,.082f,.08f,.58f,Copper);
            Block(0,1.86f,-.47f,.15f,.12f,.15f,Verdigris);
            Block(0,1.8f,-.47f,.32f,.067f,.32f,Copper);
            Block(0,1.64f,-.47f,.218f,.27f,.218f,Glass);
            Block(0,1.49f,-.47f,.26f,.051f,.26f,Iron);
            for(int i=-1;i<=1;i+=2)
            for(int j=-1;j<=1;j+=2)
                Block(i*.11f,1.64f,-.47f+j*.11f,.022f,.27f,.022f,Burnished);
        }

        internal Mesh DistrictEquipment(bool cold)
        {
            Block(0,-.285f,0,.92f,.093f,.615f,Iron);
            Block(0,-.225f,0,.78f,.06f,.55f,Copper);
            Dynamo(Vector3.zero,.207f);
            // Brass-rimmed pilot glass above the shaft.
            Block(0,.271f,0,.39f,.154f,.231f,Iron);
            Block(0,.271f,-.124f,.319f,.105f,.041f,Gold);
            Block(0,.271f,-.153f,.275f,.076f,.022f,Glass);
            for(int side=-1;side<=1;side+=2)
            {
                float x=side*.311f;
                if(!cold)
                {
                    Block(x,0,0,.139f,.422f,.251f,Verdigris);
                    Insulator(new Vector3(x,.41f,0));
                    continue;
                }
                // Exposed heat-exchanger fins on paired enamel headers.
                Block(x,.048f,0,.164f,.551f,.344f,Porcelain);
                for(int i=-3;i<=3;i++)
                    Block(x,.045f+i*.066f,0,.216f,.032f,.404f,Verdigris);
                Log(new Vector3(x,.308f,0),new Vector3(x,.308f,.45f),.047f,Copper,Gold);
            }
            return Join(cold ? "Finned condenser" : "Copper winding");
        }
    }

    public sealed partial class ValleyWorld
    {
        Mesh districtMotor, condenser;

        void FitDistrict(Transform house,Kind kind)
        {
            bool cold=kind==Kind.Warehouse;
            ref Mesh model=ref (cold ? ref condenser : ref districtMotor);
            if(!model) model=Keep(new BuildingModel().DistrictEquipment(cold));
            var unit=Draw("District kit",model,solidSurface,house).transform;
            // Keep the mill gates, the bakery shelf and the warehouse doors clear.
            unit.localPosition=kind switch
            {
                Kind.Sawmill=>new Vector3(1.52f,.67f,-.49f),
                Kind.Windmill=>new Vector3(-1.079f,1.055f,.062f),
                Kind.Bakery=>new Vector3(1.055f,1.105f,-.385f),
                _=>new Vector3(-1.50f,1.245f,-.673f)
            };
            unit.localScale=Vector3.one*(kind==Kind.Sawmill ? 1.24f : cold ? 1 : .79f);
            if(!beltWheel) beltWheel=Keep(new BuildingModel().BeltWheel());
            var rotor=Draw("Flywheel",beltWheel,solidSurface,unit).transform;
            rotor.localPosition=Vector3.back*.33f;
            rotor.localScale=Vector3.one*1.35f;
        }

        void GridLight(MeshRenderer surface,bool powered)
        {
            surface.GetPropertyBlock(props);
            float light=powered ? 1 : -1;
            if(props.GetFloat("_GridLight")==light) return;
            props.SetFloat("_GridLight",light);
            surface.SetPropertyBlock(props);
        }

        MeshRenderer LanternPool(Transform post)
        {
            var pool=Draw("Lamplight",quad,shade,post);
            pool.transform.localRotation=Quaternion.Euler(90,0,0);
            pool.transform.localScale=new Vector3(3.6f,3.6f,1);
            pool.transform.localPosition=new Vector3(-1.8f,.035f,-2.27f);
            props.Clear();
            props.SetFloat("_PoolLight",1);
            pool.SetPropertyBlock(props);
            props.Clear();
            return pool;
        }

        void RunDistrict(float dt)
        {
            for(int i=0;drawnGrid!=null && i<drawnGrid.Poles.Count;i++)
            {
                var pole=drawnGrid.Poles[i];
                bool lit=town.LampLit(pole.X,pole.Z);
                GridLight(posts[i],lit);
                pools[i].enabled=lit;
            }
            for(int i=0;i<town.Sites.Count;i++)
            {
                var site=town.Sites[i];
                if(!site.Complete) continue;
                var house=houses[i];
                if(site.Kind==Kind.FamilyCottage)
                    GridLight(house.Find("Structure").GetComponent<MeshRenderer>(),town.LampLit(site.X,site.Z));
                if(!site.DistrictKit) continue;
                var unit=house.Find("District kit");
                bool hydro=site.Kind==Kind.Sawmill;
                bool active=hydro ? town.HydroRunning : site.Kind==Kind.Warehouse ? town.ColdRunning : town.DriveRunning(site);
                GridLight(unit.GetComponent<MeshRenderer>(),active);
                if(!active || dt<=0) continue;
                unit.Find("Flywheel").Rotate(0,0,dt*240);
                if(hydro) house.Find("Waterwheel")?.Rotate(dt*30,0,0);
            }
        }

#if VALLEY_PROOF
        // Check the drawn meshes and their individual glass states, independent of global dusk lighting.
        public void VerifyDistrict()
        {
            void Check(MeshRenderer surface,bool on)
            {
                surface.GetPropertyBlock(props);
                if(!surface.enabled || !surface.gameObject.activeInHierarchy ||
                   props.GetFloat("_GridLight")!=(on ? 1 : -1))
                    throw new System.Exception("Wrong district light on "+surface.name);
            }
            if(!town.District || drawnGrid!=town.PowerGrid()) throw new System.Exception("Stale district grid");
            for(int i=0;i<drawnGrid.Poles.Count;i++)
            {
                var pole=drawnGrid.Poles[i];
                if(posts[i].GetComponent<MeshFilter>().sharedMesh!=postModels[3] ||
                    posts[i].transform.position!=Ground(pole.X,pole.Z)) throw new System.Exception("Missing lamp");
                if(pools[i].enabled!=town.LampLit(pole.X,pole.Z)) throw new System.Exception("Street lighting");
                Check(posts[i],town.LampLit(pole.X,pole.Z));
            }
            for(int i=0;i<town.Sites.Count;i++)
            {
                var s=town.Sites[i];
                var house=houses[i];
                if(s.Complete && s.Kind==Kind.FamilyCottage)
                    Check(house.Find("Structure").GetComponent<MeshRenderer>(),town.LampLit(s.X,s.Z));
                var unit=house.Find("District kit");
                if(!s.DistrictKit)
                {
                    if(unit) throw new System.Exception("Unexpected district motor");
                    continue;
                }
                if(!unit || !unit.Find("Flywheel") || s==town.HydroSite && !house.Find("Waterwheel") ||
                   unit.GetComponent<MeshFilter>().sharedMesh!=(s==town.ColdStore ? condenser : districtMotor))
                    throw new System.Exception("Missing equipment at "+s.Kind);
                Check(unit.GetComponent<MeshRenderer>(),s==town.HydroSite ? town.HydroRunning :
                    s==town.ColdStore ? town.ColdRunning : town.DriveRunning(s));
            }
        }
#endif
    }
}

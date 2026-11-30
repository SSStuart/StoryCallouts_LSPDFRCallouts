using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using Rage.Native;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StoryCallouts.Callouts
{
    [CalloutInterfaceAPI.CalloutInterface("Scouting the Port", CalloutProbability.Medium, "Suspicious person at the port")]

    internal class ScoutingThePort : Callout
    {
        private Vector3 SpawnPoint;
        private Blip EventBlip;
        private Ped Trevor, Floyd, Witness;
        private Vehicle Handler, Truck, Trailer;
        private Object SmallContainer, LargeContainer, CraneBase, CraneCabin, CraneHandler, CraneWheel1, CraneWheel2, CraneWheel3, CraneWheel4, CraneWheel5, CraneWheel6, CraneWheel7, CraneWheel8, Egg;
        private List<Object> CraneGroup;
        //private List<int> CraneRopes;
        private TasksList TrevorTasksBeforeCrane, TrevorTasksAfterCrane;
        private GameFiber CraneLogicFiber;
        private string[] TrevorTaskDialog = {
            "He should be using the ~b~container handler~w~~s~ to move containers.",
            "He should be on his way to the ~b~container crane~w~~s~.",
            "He's moving containers with the ~b~crane~w~~s~; I hope he's certified to do that...",
            "It looks like he's going to deliver a container to the ~b~Los Santos Naval Port~w~~s~." };
        private bool NearSpawnMessageSent, IntroductionDialog, FloydExitHandler, TrevorCraneLogicStarted, TaskInterrupted, EggTriggered;
        private int WitnessVariant, InterruptedTaskIndex;

        public override bool OnBeforeCalloutDisplayed()
        {
            SpawnPoint = new Vector3(-26.28723f, -2510.657f, 6.031437f);
            ShowCalloutAreaBlipBeforeAccepting(SpawnPoint, 50f);
            //AddMinimumDistanceCheck(200f, SpawnPoint);
            AddMinimumDistanceCheck(20f, SpawnPoint);
            CalloutMessage = "Suspicious person at the port";
            CalloutPosition = SpawnPoint;
            Functions.PlayScannerAudioUsingPosition("ASSISTANCE_REQUIRED IN_OR_ON_POSITION", SpawnPoint);

            WitnessVariant = MathHelper.GetRandomInteger(2);

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Trevor = Characters.Trevor.Create(new Vector3(-111.1361f, -2426.451f, 6.000003f), 0, this.GetType().Name);

            Handler = new Vehicle("HANDLER", new Vector3(-131.58f, -2414.97f, 6.20f), 180f);
            Trevor.WarpIntoVehicle(Handler, -1);

            Floyd = Characters.Floyd.Create(new Vector3(-111.1361f, -2426f, 6.000003f), 0, this.GetType().Name);
            Floyd.AttachTo(Handler, 0, new Vector3(-1.3f, -0.2f, 2.85f), new Rotator());
            Floyd.Tasks.PlayAnimation("missheistdockssetup1ig_14", "floyd_take_this_to_the_loading_area", 1f, AnimationFlags.Loop);

            Witness = new Ped("S_M_Y_DOCKWORK_01", new Vector3(-49.51315f, -2507.929f, 7.396174f), 260f);
            if (WitnessVariant == 0)
            {
                // Chief
                Witness.SetVariation(0, 1, 1);
                Witness.SetVariation(3, 1, 0);
                Witness.SetVariation(4, 1, 2);
                Witness.SetVariation(8, 1, 0);
            }

            SmallContainer = new Object("prop_container_03b", new Vector3(44.10913f, -2477.358f, 5.1f), 60f)
            {
                IsPositionFrozen = false
            };

            CraneGroup = new List<Object>();
            CraneBase = new Object("prop_dock_rtg_ld", new Vector3(-53.1f, -2415.6f, 5.2f), 180f);
            CraneGroup.Add(CraneBase);
            // Crane 8 wheels
            // [N-E Group] Most North-East wheel, then going West
            CraneWheel1 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel1.AttachTo(CraneBase, 0, new Vector3(4.75f, 9.4f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel1);
            // [N-E Group]
            CraneWheel2 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel2.AttachTo(CraneBase, 0, new Vector3(3.35f, 9.4f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel2);
            // [N-W Group]
            CraneWheel3 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel3.AttachTo(CraneBase, 0, new Vector3(-3.55f, 9.4f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel3);
            // [N-W Group]
            CraneWheel4 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel4.AttachTo(CraneBase, 0, new Vector3(-5f, 9.4f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel4);
            // [S-E Group] Most South-East wheel, then going West
            CraneWheel5 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel5.AttachTo(CraneBase, 0, new Vector3(4.75f, -9f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel5);
            // [S-E Group]
            CraneWheel6 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel6.AttachTo(CraneBase, 0, new Vector3(3.35f, -9f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel6);
            // [S-W Group]
            CraneWheel7 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel7.AttachTo(CraneBase, 0, new Vector3(-3.55f, -9f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel7);
            // [S-W Group]
            CraneWheel8 = new Object("p_dock_rtg_ld_wheel", new Vector3());
            CraneWheel8.AttachTo(CraneBase, 0, new Vector3(-5f, -9f, 0.6f), new Rotator());
            CraneGroup.Add(CraneWheel8);

            CraneCabin = new Object("p_dock_rtg_ld_cab", new Vector3());
            CraneCabin.AttachTo(CraneBase, 0, new Vector3(0f, 0f, 18f), new Rotator());
            CraneCabin.IsCollisionEnabled = true;
            CraneGroup.Add(CraneCabin);

            CraneHandler = new Object("p_dock_crane_sld_s", new Vector3(-53.59f, -2415.79f, 14.46f), 0f);
            CraneHandler.AttachTo(CraneCabin, 0, new Vector3(0f, 1f, -5f), new Rotator(0, 0, 90));
            CraneGroup.Add(CraneHandler);

            LargeContainer = new Object("port_xr_cont_01", new Vector3(-46.8f, -2417.8f, 5.15f), 0f);

            Truck = new Vehicle("HAULER", new Vector3(-117.99f, -2416.63f, 6.23f), 91f);

            Trailer = new Vehicle("DOCKTRAILER", new Vector3(-110.5f, -2416.45f, 6.2f), 91f);
            NativeFunction.Natives.SET_VEHICLE_EXTRA(Trailer, 1, true);
            Truck.Trailer = Trailer;

            TrevorTasksBeforeCrane = new TasksList(Trevor, EndBehavior.Nothing);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(-118.9646f, -2436.569f, 6.196235f), 10, 5, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(-72.21616f, -2454.894f, 5.438349f), 10, 10, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(46.65314f, -2454.86f, 5.440436f), 10, 5, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(48.18491f, -2469.628f, 5.440372f), 5, 3, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(43.72155f, -2479.251f, 5.442727f), 3, 1, VehicleDrivingFlags.IgnorePathFinding);
            TrevorTasksBeforeCrane.AddAttachContainer(Handler, SmallContainer);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(37.94017f, -2486.109f, 5.443123f), 3, 1, VehicleDrivingFlags.IgnorePathFinding);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(2.400349f, -2506.043f, 5.441128f), 10, 10, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(-80.96181f, -2447.418f, 5.444005f), 10, 10, VehicleDrivingFlags.Normal);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(-92.09657f, -2451.093f, 5.416081f), 3, 3, VehicleDrivingFlags.IgnorePathFinding);
            TrevorTasksBeforeCrane.AddDriveTask(new Vector3(-98.81557f, -2459.941f, 5.448578f), 3, 1, VehicleDrivingFlags.IgnorePathFinding);
            TrevorTasksBeforeCrane.AddDropContainer(SmallContainer);
            TrevorTasksBeforeCrane.AddExitVehicleTask();
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-49.2177f, -2404.258f, 6f), 2, 1, true, true, 183, 60 * 3);
            TrevorTasksBeforeCrane.AddClimbLadderTask(new Vector3(-49.20451f, -2405.5f, 8.879828f), 10);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-57.48262f, -2405.584f, 16.18025f), 0.5f, 1, false, true, 90, 20);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-57.52355f, -2407.567f, 16.18025f), 1, 1, false, true, 180, 5);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-50.65455f, -2407.791f, 16.19993f), 1, 1, false, true, 0, 20);
            TrevorTasksBeforeCrane.AddClimbLadderTask(new Vector3(-50.61413f, -2406.653f, 20.22276f), 10);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-50.62403f, -2405.424f, 20.19923f), 1, 0.3f, false, true, 5);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-48.3f, -2405.504f, 20.23797f), 1, 0.3f, false, true, 180, 5);
            TrevorTasksBeforeCrane.AddClimbLadderTask(new Vector3(-48.65328f, -2406.554f, 23.30285f));
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-48.83541f, -2414.996f, 23.30286f), 1, 1, false, true, 90);
            TrevorTasksBeforeCrane.AddClimbTask(5);
            TrevorTasksBeforeCrane.AddWalkTask(new Vector3(-51.67877f, -2414.726f, 24.38575f), 1, 0.2f, false, true, 0, 10);
            TrevorTasksBeforeCrane.AddClimbLadderTask(new Vector3(-51.69722f, -2413.449f, 21.59488f), 10);


            TrevorTasksAfterCrane = new TasksList(Trevor);
            TrevorTasksAfterCrane.AddClimbLadderTask(new Vector3(-108.4995f, -2414.677f, 24.38548f), 10);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(4.3f, -0.5f, 18f), CraneBase, 1, 0.5f, false, true, 0, 30);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(4.5f, -9f, 18f), CraneBase, 1, 0.5f, false, false, 31, 30);
            TrevorTasksAfterCrane.AddTakePicture(new Vector3(-161f, -2362f, 13f), "prop_phone_ing_02", 10);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(4.3f, -0.5f, 18f), CraneBase, 1, 0.5f, false, true, -90, 6);
            TrevorTasksAfterCrane.AddClimbTask(5);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(-4.3f, -0.5f, 18f), CraneBase, 1, 0.5f, false, true, 0, 30);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(-4.3f, -9f, 18f), CraneBase, 1, 0.5f, false, true, 0, 30);
            TrevorTasksAfterCrane.AddClimbLadderTask(new Vector3(-105.4904f, -2405.451f, 20.1997f), 20);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(-2.5f, -9f, 15f), CraneBase, 1, 0.5f, false, true, 180, 30);
            TrevorTasksAfterCrane.AddClimbLadderTask(new Vector3(-107.4833f, -2407.652f, 16.17441f), 20);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(4.3f, -9, 11), CraneBase, 1, 0.5f, false, true, 0, 20);
            TrevorTasksAfterCrane.AddWalkTaskRelativeEntity(new Vector3(-4f, -10f, 4f), CraneBase, 1, 0.5f, false, true, 0, 20);
            TrevorTasksAfterCrane.AddClimbLadderTask(new Vector3(-106.0616f, -2404.262f, 6.002717f), 20);
            // On the ground
            TrevorTasksAfterCrane.AddWalkTask(Truck.GetOffsetPositionRight(-2), 1.5f, 4f, true, false, 0, 60 * 3);
            TrevorTasksAfterCrane.AddEnterVehicleTask(Truck, -1);
            TrevorTasksAfterCrane.AddDriveTask(new Vector3(480.2775f, -3111.479f, 7.064042f), 30, 5, VehicleDrivingFlags.Normal | VehicleDrivingFlags.FollowTraffic, 60 * 10);
            TrevorTasksAfterCrane.AddExitVehicleTask();
            TrevorTasksAfterCrane.AddWalkTask(new Vector3(484.8465f, -3110.913f, 6.33468f), 2, 1, true);

            Egg = new Object("hei_prop_hei_keypad_01", new Vector3(-48.6f, -2442.9f, 6.3f), 56f);

            EventBlip = new Blip(Witness)
            {
                Color = Main.calloutWaypointColor,
                IsRouteEnabled = true,
                Name = "Suspicious person at the port"
            };

            NearSpawnMessageSent = false;
            IntroductionDialog = false;
            FloydExitHandler = false;
            TrevorCraneLogicStarted = false;
            TaskInterrupted = false;
            InterruptedTaskIndex = 0;
            EggTriggered = false;

            return base.OnCalloutAccepted();
        }

        public override void Process()
        {
            base.Process();

            Entity entryDoor = World.GetClosestEntity(World.GetEntities(new Vector3(19.40451f, -2529.702f, 5.047173f), 0.5f, GetEntitiesFlags.ConsiderAllObjects), new Vector3(19.40451f, -2529.702f, 5.047173f));
            Entity exitDoor = World.GetClosestEntity(World.GetEntities(new Vector3(10.64414f, -2542.213f, 5.047173f), 0.5f, GetEntitiesFlags.ConsiderAllObjects), new Vector3(19.40451f, -2529.702f, 5.047173f));
            if (entryDoor)
                entryDoor.Delete();
            if (exitDoor)
                exitDoor.Delete();

            if (Game.LocalPlayer.Character.DistanceTo(Trevor) < 10 && !TaskInterrupted)
            {
                Game.LogTrivial("Player near trevor, interrupting task");
                if (!TrevorTasksBeforeCrane.TaskFinished)
                {
                    InterruptedTaskIndex = TrevorTasksBeforeCrane.AbortTasks(false);
                    TaskInterrupted = true;
                    Game.LogTrivial($"Before crane tasks interrupted at {InterruptedTaskIndex}");
                }
                else if (TrevorTasksBeforeCrane.TaskFinished && !TrevorTasksAfterCrane.TaskFinished)
                {
                    InterruptedTaskIndex = TrevorTasksAfterCrane.AbortTasks(false);
                    TaskInterrupted = true;
                    Game.LogTrivial($"After crane tasks interrupted at {InterruptedTaskIndex}");
                }

                Game.LogTrivial("Waiting for player to go away, or Trevor to be arrested...");
                while (Game.LocalPlayer.Character.DistanceTo(Trevor) < 12 && !Functions.IsPedArrested(Trevor) && !Functions.IsPedGettingArrested(Trevor) && Trevor.IsAlive)
                {
                    GameFiber.Wait(500);
                }
                if (!Functions.IsPedArrested(Trevor) && !Functions.IsPedGettingArrested(Trevor) && Trevor.IsAlive)
                {
                    Game.LogTrivial("Trevor is free, resuming task");
                    if (!TrevorTasksBeforeCrane.TaskFinished)
                    {
                        TrevorTasksBeforeCrane.StartTasks(InterruptedTaskIndex);
                        TaskInterrupted = false;
                        Game.LogTrivial("Before crane tasks resumed");
                    }
                    else if (TrevorTasksBeforeCrane.TaskFinished && !TrevorTasksAfterCrane.TaskFinished)
                    {
                        TrevorTasksAfterCrane.StartTasks(InterruptedTaskIndex);
                        TaskInterrupted = false;
                        Game.LogTrivial("After crane tasks resumed");
                    }
                }
                else
                {
                    End();
                }
            }

            if (!NearSpawnMessageSent && Game.LocalPlayer.Character.DistanceTo2D(SpawnPoint) < 200)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Sending CI message");

                CalloutInterfaceAPI.Functions.SendMessage(this, "A suspicious person was reported at the Port of Los Santos.");
                NearSpawnMessageSent = true;
            }

            if (Game.LocalPlayer.Character.DistanceTo2D(Witness) < 2)
            {
                NativeFunction.Natives.TASK_TURN_PED_TO_FACE_ENTITY(Witness, Game.LocalPlayer.Character, 5000);

                if (!IntroductionDialog)
                {
                    if (!Game.IsControlPressed(0, GameControl.Context))
                    {
                        Game.DisplayHelp("Press ~INPUT_CONTEXT~ to talk to the witness");
                    }
                    else
                    {
                        Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Talked to witness");

                        EventBlip.Delete();
                        TrevorTasksBeforeCrane.StartTasks();

                        Game.HideHelp();
                        if (WitnessVariant == 0)
                            Game.DisplaySubtitle("<C>Union boss:</C> One of the regular workers came in with someone I've never seen before, and he seemed a little nervous. This seems suspicious to me; let me see what he's supposed to be doing...");
                        else
                            Game.DisplaySubtitle("<C>Worker:</C> I saw one of my coworkers with someone I'd never seen before, and then I overheard some strange bits of conversation. Let me see what he's supposed to be working on...");

                        GameFiber.Wait(8000);

                        Game.DisplaySubtitle((WitnessVariant == 0 ? "<C>Union boss:</C> " : "<C>Worker:</C> ") + TrevorTaskDialog[0]);

                        GameFiber.Wait(4000);

                        Game.DisplayHelp("Search for the suspect. You can check back at any time to ask what he's currently doing.");

                        GameFiber.Wait(5000);

                        IntroductionDialog = true;
                    }
                }
                else
                {
                    if (!Game.IsControlPressed(0, GameControl.Context))
                    {
                        Game.DisplayHelp("Press ~INPUT_CONTEXT~ to talk to the witness");
                    }
                    else
                    {
                        Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Asking witness for current state");

                        string dialogTask = "I don't know where he is";
                        switch (TrevorTasksBeforeCrane.GetCurrentTaskIndex() + TrevorTasksAfterCrane.GetCurrentTaskIndex())
                        {
                            case int n when n <= 11:
                                dialogTask = TrevorTaskDialog[0];
                                break;
                            case int n when n <= 22:
                                dialogTask = TrevorTaskDialog[1];
                                break;
                            case int n when n <= 35:
                                dialogTask = TrevorTaskDialog[2];
                                break;
                            case int n when n > 35:
                                dialogTask = TrevorTaskDialog[3];
                                break;
                            default:
                                break;
                        }
                        Game.DisplaySubtitle(dialogTask);
                    }
                }
            }

            if (!TaskInterrupted && !FloydExitHandler && TrevorTasksBeforeCrane.GetCurrentTaskIndex() >= 13)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Detaching Floyd from Handler");

                Floyd.Detach();
                Floyd.Position = Handler.GetOffsetPosition(new Vector3(-1.3f, -0.2f, -10f));
                GameFiber.Yield();
                Floyd.Position = Handler.GetOffsetPosition(new Vector3(-1.5f, -0.7f, 2.5f));
                Floyd.Heading = Handler.Heading + 40f;
                Floyd.Tasks.PlayAnimation("missheistdockssetup1ig_14", "floyd_climb_down", 1f, AnimationFlags.None).WaitForCompletion(10000);
                GameFiber.Wait(2000);
                GameFiber.StartNew(delegate
                {
                    Floyd.Tasks.FollowNavigationMeshToPosition(Truck.GetOffsetPositionRight(2), 180, 1).WaitForCompletion(60000);
                    Floyd.Tasks.EnterVehicle(Truck, 0);
                });

                FloydExitHandler = true;
            }

            if (!TaskInterrupted && !TrevorCraneLogicStarted && TrevorTasksBeforeCrane.TaskFinished)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Attaching Trevor to Crane and starting sequence");

                Trevor.AttachTo(CraneCabin, 0, new Vector3(0.1f, -1.5f, -1.8f), new Rotator());
                Trevor.Tasks.PlayAnimation("missheistdockssetup1trevor_crane", "idle", 1f, AnimationFlags.Loop);

                CraneLogicFiber = GameFiber.StartNew(CraneContainerLogic);

                TrevorCraneLogicStarted = true;
            }

            // Relocate the player if stuck inside the cabin
            if (Game.LocalPlayer.Character.DistanceTo(CraneCabin.GetOffsetPosition(new Vector3(0, -1.5f, -1.5f))) < 1f && Game.LocalPlayer.Character.IsSprinting)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Player stuck inside Crane cabin, teleporting out");

                Game.LocalPlayer.HasControl = false;
                Game.FadeScreenOut(200, true);
                Game.LocalPlayer.Character.Position = CraneCabin.GetOffsetPosition(new Vector3(-1.5f, -1.5f, -1.5f));
                Game.LocalPlayer.Character.Heading = 180f;
                Game.FadeScreenIn(200, true);
                Game.LocalPlayer.HasControl = true;
            }

            if (Game.LocalPlayer.Character.DistanceTo(new Vector3(-48.6f, -2442.9f, 6.3f)) < 1 && Game.IsControlPressed(0, GameControl.Context) && !EggTriggered)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] What's this button? Woops");

                World.SpawnExplosion(CraneCabin.Position, 1, 20f, true, false, 0.5f);
                foreach (var CranePart in CraneGroup)
                {
                    if (CranePart.Exists())
                        CranePart.Detach();
                }
                CraneBase.IsPositionFrozen = false;

                EggTriggered = true;
            }

            if (Game.IsKeyDown(Keys.End)
                || Trevor.IsDead || TrevorTasksAfterCrane.TaskFinished)
                End();
        }

        public override void End()
        {
            Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Ending callout");

            base.End();

            if (CraneLogicFiber != null && CraneLogicFiber.IsAlive)
                CraneLogicFiber.Abort();

            if (EventBlip.Exists())
                EventBlip.Delete();
            if (Trevor.Exists())
                Trevor.Dismiss();
            if (Floyd.Exists())
            {
                Floyd.Detach();
                Floyd.Dismiss();
            }
            if (Witness.Exists())
                Witness.Dismiss();
            if (Handler.Exists())
                Handler.Dismiss();
            if (SmallContainer.Exists())
                SmallContainer.Dismiss();
            if (Truck.Exists())
                Truck.Dismiss();
            if (Trailer.Exists())
                Trailer.Dismiss();
            if (LargeContainer.Exists())
                LargeContainer.Dismiss();
            if (Egg.Exists())
                Egg.Dismiss();

            // Wait for the player to be far from the crane before dismissing the parts
            while (Game.LocalPlayer.Character.DistanceTo2D(new Vector3(-53.1f, -2415.6f, 5.2f)) < 100)
            {
                GameFiber.Wait(500);
            }
            foreach (var CranePart in CraneGroup)
            {
                if (CranePart.Exists())
                    CranePart.Dismiss();
            }

            Game.LogTrivial($"[{Main.pluginName}] 'Scouting the Port' callout has ended.");
        }

        private void CraneContainerLogic()
        {
            float craneHandlerVerticalPos = -5f;
            float craneSpeed = 0f;
            GameFiber.StartNew(delegate
            {
                while (Trevor.Exists() && Trevor.IsAlive && !Functions.IsPedGettingArrested(Trevor) && !Functions.IsPedArrested(Trevor) && Functions.IsCalloutRunning())
                {
                    GameFiber.Yield();
                }
                return;
            });

            GameFiber.Wait(5000);

            // Picking up the container
            Game.LogTrivial("Unwinding rope");
            while (CraneHandler.DistanceTo(LargeContainer) > 7.2f)
            {
                GameFiber.Wait(1);
                // Dérouler les cordes
                craneHandlerVerticalPos -= 0.03f;
                CraneHandler.AttachTo(CraneCabin, 0, new Vector3(0f, 1f, craneHandlerVerticalPos), new Rotator(0, 0, 90));
            }

            Game.LogTrivial("Attaching container");
            GameFiber.Wait(2000);
            LargeContainer.AttachTo(CraneHandler, 0, new Vector3(1.2f, 6f, -3), new Rotator(0, 0, 90));
            GameFiber.Wait(2000);

            Game.LogTrivial("Winding rope");
            while (CraneHandler.DistanceTo(CraneCabin) > 5f)
            {
                GameFiber.Wait(1);
                // Enrouler les cordes
                craneHandlerVerticalPos += 0.03f;
                CraneHandler.AttachTo(CraneCabin, 0, new Vector3(0f, 1f, craneHandlerVerticalPos), new Rotator(0, 0, 90));
            }
            GameFiber.Wait(2000);

            // Move to the other end
            Game.LogTrivial("Moving to the other end");
            while (CraneBase.Exists() && CraneBase.DistanceTo2D(new Vector3(-111.5f, -2416.45f, 6.2f)) > 2)
            {
                GameFiber.Wait(1);
                craneSpeed = MathHelper.Min(0.05f, craneSpeed + 0.001f);
                CraneBase.SetPositionX(CraneBase.Position.X - craneSpeed);
                // Move Trevor and the plyaer if on the crane
                if (IsEntityStandingOnCrane(Game.LocalPlayer.Character))
                    Game.LocalPlayer.Character.SetPositionX(Game.LocalPlayer.Character.Position.X - craneSpeed);
            }
            Game.LogTrivial("Stopping");
            while (craneSpeed > 0f)
            {
                GameFiber.Wait(1);
                craneSpeed -= 0.005f;
                CraneBase.SetPositionX(CraneBase.Position.X - craneSpeed);
            }
            GameFiber.Wait(4000);

            // Putting the container on the truck
            Game.LogTrivial("Unwinding rope");
            while (CraneHandler.DistanceTo(Trailer) > 3.6f)
            {
                GameFiber.Wait(1);
                // Dérouler les cordes
                craneHandlerVerticalPos -= 0.03f;
                CraneHandler.AttachTo(CraneCabin, 0, new Vector3(0f, 1f, craneHandlerVerticalPos), new Rotator(0, 0, 90));
            }
            GameFiber.Wait(2000);

            Game.LogTrivial("'Attaching' container to trailer");
            NativeFunction.Natives.SET_VEHICLE_EXTRA(Trailer, 1, false);    // Not working, container doesnt reappear
            //LargeContainer.Delete();
            LargeContainer.AttachTo(Trailer, 0, new Vector3(1.2f, 5.5f, 0.3f), new Rotator(0, 0, 90));  // Attach the real container instead
            GameFiber.Wait(3000);

            Game.LogTrivial("Winding rope");
            while (CraneHandler.DistanceTo(CraneCabin) > 5f)
            {
                GameFiber.Wait(1);
                // Enrouler les cordes
                craneHandlerVerticalPos += 0.03f;
                CraneHandler.AttachTo(CraneCabin, 0, new Vector3(0f, 1f, craneHandlerVerticalPos), new Rotator(0, 0, 90));
            }

            Trevor.Tasks.Clear();
            Trevor.Detach();
            Trevor.Position = CraneBase.GetOffsetPosition(new Vector3(0, 0, -50));
            GameFiber.Yield();
            Trevor.Position = CraneBase.GetOffsetPosition(new Vector3(-1.5f, -1.9f, 16.6f));
            TrevorTasksAfterCrane.StartTasks();
        }

        private bool IsEntityStandingOnCrane(Entity entity)
        {
            Vector3 EntityPos = entity.Position;

            Vector3 BBoxSide_Pos1 = CraneBase.GetOffsetPosition(new Vector3(5, -6, 1.5f));
            Vector3 BBoxSide_Pos2 = CraneBase.GetOffsetPosition(new Vector3(-5, -11, 20));
            Vector3 BBoxTop_Pos1 = CraneBase.GetOffsetPosition(new Vector3(5, 11, 16));
            Vector3 BBoxTop_Pos2 = CraneBase.GetOffsetPosition(new Vector3(-5, -11, 20));

            bool EntityInBBoxSide = (EntityPos.X >= BBoxSide_Pos1.X && EntityPos.X <= BBoxSide_Pos2.X)
                                    && (EntityPos.Y >= BBoxSide_Pos1.Y && EntityPos.Y <= BBoxSide_Pos2.Y)
                                    && (EntityPos.Z >= BBoxSide_Pos1.Z && EntityPos.Z <= BBoxSide_Pos2.Z);
            bool EntityInBBoxTop = (EntityPos.X >= BBoxTop_Pos1.X && EntityPos.X <= BBoxTop_Pos2.X)
                                    && (EntityPos.Y >= BBoxTop_Pos1.Y && EntityPos.Y <= BBoxTop_Pos2.Y)
                                    && (EntityPos.Z >= BBoxTop_Pos1.Z && EntityPos.Z <= BBoxTop_Pos2.Z);

            return EntityInBBoxSide || EntityInBBoxTop;
        }
    }
}

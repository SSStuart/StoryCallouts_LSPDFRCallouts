using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using Rage;
using Rage.Native;
using System.Windows.Forms;

namespace StoryCallouts.Callouts
{
    [CalloutInterfaceAPI.CalloutInterface("Father/Son", CalloutProbability.Medium, "Pursuit of a truck carrying a boat", "Code 3")]

    internal class FatherSon : Callout
    {
        private Vector3 SpawnPoint, TruckTarget;
        private Blip EventBlip;
        private LHandle Pursuit;
        private Ped Michael, Franklin, Jimmy, TruckDriver, BoatThief;
        private Vehicle AmandaCar, Truck, Trailer;
        private uint FranklinJumpDelay;
        private bool NearSpawnMessageSent, ChaseCreated, FranklinJumped, FranklinLanded, TruckNearEnd, MichaelAIEnabled, TruckDriverOut, ThiefDetached;
        private Object Egg;
        private GameFiber FranklinJumpFiber;

        public override bool OnBeforeCalloutDisplayed()
        {
            SpawnPoint = new Vector3(-412.719f, -1070.938f, 36.54415f);
            ShowCalloutAreaBlipBeforeAccepting(SpawnPoint, 50f);
            AddMinimumDistanceCheck(200f, SpawnPoint);
            CalloutMessage = "Pursuit of a truck carrying a boat";
            CalloutPosition = SpawnPoint;
            Functions.PlayScannerAudioUsingPosition("WE_HAVE CRIME_GRAND_THEFT_AUTO IN_OR_ON_POSITION CRIME_SHOTS_FIRED", SpawnPoint);

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            Truck = new Vehicle("PHANTOM", SpawnPoint, 180f);

            Trailer = new Vehicle("TR3", Truck.GetOffsetPositionFront(-15), 180f);
            Truck.Trailer = Trailer;

            TruckDriver = new Ped("G_M_Y_SALVAGOON_01", Truck.GetOffsetPositionRight(-2f), 180f);
            TruckDriver.WarpIntoVehicle(Truck, -1);

            BoatThief = new Ped("G_M_Y_SALVAGOON_01", Trailer.GetOffsetPositionUp(4f), 180f)
            {
                CanAttackFriendlies = false,
                RelationshipGroup = RelationshipGroup.Gang1
            };
            BoatThief.Inventory.GiveNewWeapon("WEAPON_PISTOL", 100, true);
            BoatThief.AttachTo(Trailer, 0, new Vector3(0, -2.5f, 2.5f), new Rotator(0, 0, 180f));

            AmandaCar = Vehicles.AmandaCar.Create(Truck.GetOffsetPositionFront(-30f), 180);
            AmandaCar.ConvertibleRoofState = VehicleConvertibleRoofState.Lowered;

            Michael = Characters.Michael.Create(AmandaCar.GetOffsetPositionRight(-2f), 0, this.GetType().Name);
            Michael.Inventory.GiveNewWeapon("WEAPON_PISTOL", 100, true);
            Michael.WarpIntoVehicle(AmandaCar, -1);

            Franklin = Characters.Franklin.Create(Trailer.GetOffsetPositionUp(4f), 0, this.GetType().Name);
            Franklin.RelationshipGroup = RelationshipGroup.Gang1;
            Franklin.AttachTo(Trailer, 0, new Vector3(-0.2f, -7.2f, 2.4f), new Rotator(0, 0, 180f));

            Jimmy = Characters.Jimmy.Create(AmandaCar.GetOffsetPositionRight(2f), 0, this.GetType().Name);
            Jimmy.WarpIntoVehicle(AmandaCar, 1);

            Egg = new Object("prop_controller_01", Trailer.Position);
            Egg.AttachTo(Trailer, 0, new Vector3(0.9f, -3.5f, 2f), new Rotator(-40, 0, -90f));

            EventBlip = new Blip(SpawnPoint)
            {
                Color = Main.calloutWaypointColor,
                IsRouteEnabled = true,
                Name = "Pursuit of a truck carrying a boat"
            };

            NearSpawnMessageSent = false;
            ChaseCreated = false;
            FranklinJumped = false;
            FranklinLanded = false;
            MichaelAIEnabled = false;
            TruckDriverOut = false;
            ThiefDetached = false;

            return base.OnCalloutAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (!NearSpawnMessageSent && Game.LocalPlayer.Character.DistanceTo2D(SpawnPoint) < 400)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Sending CI message");

                CalloutInterfaceAPI.Functions.SendMessage(this, "Gunshots reported on the highway between a car and a truck carrying a boat");
                NearSpawnMessageSent = true;
            }

            if (!ChaseCreated && Game.LocalPlayer.Character.DistanceTo2D(SpawnPoint) < 350)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Starting chase");

                EventBlip.Delete();
                Pursuit = Functions.CreatePursuit();
                Functions.AddPedToPursuit(Pursuit, Michael);
                Functions.AddPedToPursuit(Pursuit, Franklin);
                Functions.AddPedToPursuit(Pursuit, TruckDriver);
                Functions.AddPedToPursuit(Pursuit, BoatThief);
                Functions.SetPursuitDisableAIForPed(Michael, true);
                Functions.SetPursuitDisableAIForPed(Franklin, true);
                Functions.SetPursuitDisableAIForPed(BoatThief, true);
                Functions.SetPursuitIsActiveForPlayer(Pursuit, true);

                TruckTarget = new Vector3(600.3416f, -2668.08f, 43.0523f);
                TruckDriver.Tasks.DriveToPosition(TruckTarget, 30f, VehicleDrivingFlags.Emergency);
                BoatThief.Tasks.FireWeaponAt(Franklin, -1, FiringPattern.BurstFirePistol);

                Michael.Tasks.ChaseWithGroundVehicle(TruckDriver);

                Franklin.Tasks.Cower(-1);

                FranklinJumpDelay = Game.GameTime + 1000 * 40;

                ChaseCreated = true;
            }

            if (ChaseCreated && !FranklinJumped && Game.GameTime > FranklinJumpDelay)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Franklin should jump from the boat");
                FranklinJumped = true;
                FranklinJumpFiber = GameFiber.StartNew(delegate
                {
                    NativeFunction.Natives.TASK_VEHICLE_FOLLOW(Michael, AmandaCar, Trailer, 100f, 0, 12);

                    while (AmandaCar.DistanceTo(Trailer.GetOffsetPosition(new Vector3(0, -12f, -1))) > 1f && Game.GameTime < FranklinJumpDelay + 20000)
                    {
                        GameFiber.Wait(500);
                    }

                    JumpFromBoat(Franklin);

                    bool landedInVehicle = true;
                    while (Franklin.Exists() && AmandaCar.Exists() && Franklin.DistanceTo(AmandaCar) > 1f && Franklin.DistanceTo2D(AmandaCar) < 15 && Franklin.IsInAir)
                    {
                        GameFiber.Yield();
                        if (AmandaCar.DistanceTo(Trailer.GetOffsetPosition(new Vector3(0, -12f, -1))) >= 2f)
                        {
                            landedInVehicle = false;
                            return;
                        }
                    }
                    Franklin.CanRagdoll = true;
                    if (landedInVehicle)
                    {
                        GameFiber.Wait(500);
                        Franklin.WarpIntoVehicle(AmandaCar, 0);
                        GameFiber.Wait(2000);
                    }
                    else
                    {
                        Franklin.IsRagdoll = true;
                    }
                    Functions.SetPursuitDisableAIForPed(Franklin, false);
                    Michael.Tasks.ChaseWithGroundVehicle(TruckDriver);
                });
            }

            if (!TruckDriverOut && (!TruckDriver.Exists() || TruckDriver.IsDead || !TruckDriver.IsInVehicle(Truck, true)))
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Truck driver left the truck");
                if (!FranklinJumped)
                {
                    JumpFromBoat(Franklin);
                    FranklinJumped = true;
                }

                TruckDriverOut = true;
            }

            if (!ThiefDetached && BoatThief.Exists() && (BoatThief.IsDead || BoatThief.IsRagdoll || Functions.IsPedGettingArrested(BoatThief) || (TruckDriverOut && Truck.Exists() && Truck.Speed < 1)))
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Detaching thief from boat");

                BoatThief.AttachTo(Trailer, 0, new Vector3(0, -2.5f, 2.8f), new Rotator(0, 0, 180f));
                BoatThief.Detach();
                Functions.SetPursuitDisableAIForPed(BoatThief, false);

                ThiefDetached = true;
            }

            if (!MichaelAIEnabled && Michael.Exists() && Michael.IsAlive && (!TruckDriver.Exists() || TruckDriver.IsDead || Functions.IsPedArrested(TruckDriver) || !Michael.IsInVehicle(AmandaCar, true)))
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Reenabling Michael AI");

                Functions.SetPursuitDisableAIForPed(Michael, false);
                MichaelAIEnabled = true;
            }

            if (!TruckNearEnd && ChaseCreated && TruckDriver.Exists() && Truck.DistanceTo2D(TruckTarget) < 50)
            {
                Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Reenabling truck driver AI");

                TruckDriver.Tasks.Clear();
                Functions.SetPursuitDisableAIForPed(TruckDriver, false);

                TruckNearEnd = true;
            }

            if (Game.IsKeyDown(Keys.End)
                || (ChaseCreated && !Functions.IsPursuitStillRunning(Pursuit)))
                End();
        }

        private void JumpFromBoat(Ped pedJumping)
        {
            pedJumping.Heading = Trailer.Heading - 170;
            pedJumping.Tasks.StandStill(1000).WaitForCompletion(2000);
            pedJumping.CanRagdoll = false;
            pedJumping.Tasks.PlayAnimation("anim@veh@btype@side_ps@base", "jump_out", 1f, AnimationFlags.StayInEndFrame);
            GameFiber.Sleep(500);
            pedJumping.Detach();
            pedJumping.Velocity = Trailer.Velocity / 1.5f;
        }

        public override void End()
        {
            Game.LogTrivial($"[{Main.pluginName} - '{this.GetType().Name}'] Ending callout");

            base.End();

            if (Pursuit != null && Functions.IsPursuitStillRunning(Pursuit))
                Functions.ForceEndPursuit(Pursuit);

            if (FranklinJumpFiber != null && FranklinJumpFiber.IsAlive)
                FranklinJumpFiber.Abort();

            if (EventBlip.Exists())
                EventBlip.Delete();
            if (Michael.Exists())
                Michael.Dismiss();
            if (Franklin.Exists())
            {
                Franklin.Detach();
                Franklin.Dismiss();
            }
            if (Jimmy.Exists())
                Jimmy.Dismiss();
            if (TruckDriver.Exists())
                TruckDriver.Dismiss();
            if (BoatThief.Exists())
            {
                BoatThief.Detach();
                BoatThief.Dismiss();
            }
            if (AmandaCar.Exists())
                AmandaCar.Dismiss();
            if (Truck.Exists())
                Truck.Dismiss();
            if (Egg.Exists())
                Egg.Dismiss();
            if (Trailer.Exists())
                Trailer.Dismiss();

            Game.LogTrivial($"[{Main.pluginName}] '{this.GetType().Name}' callout has ended.");
        }
    }
}

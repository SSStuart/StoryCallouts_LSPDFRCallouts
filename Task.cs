using LSPD_First_Response.Mod.API;
using Rage;
using Rage.Native;

namespace StoryCallouts
{
    internal abstract class Task
    {
        public Vector3 Position { get; protected set; }
        protected Ped _ped;
        protected int _timeoutSec;
        protected Rage.Task _task;

        public virtual bool Execute()
        {
            int counterSec = 0;
            if (_task != null)
            {
                do
                {
                    GameFiber.Wait(100);
                    counterSec++;
                }
                while (counterSec < _timeoutSec * 10 && _task != null && _ped.Exists() && _ped.IsAlive && (_ped.Tasks.CurrentTaskStatus == TaskStatus.InProgress || _ped.Tasks.CurrentTaskStatus == TaskStatus.Interrupted) && !Functions.IsPedGettingArrested(_ped) && !Functions.IsPedArrested(_ped));
                Game.LogTrivial(_task.Status.ToString());
                if (_ped.Exists())
                    _ped.Tasks.Clear();

                if (!_ped.Exists() || !_ped.IsAlive || Functions.IsPedGettingArrested(_ped) || Functions.IsPedArrested(_ped) || Functions.IsPedStoppedByPlayer(_ped))
                    return false;
                else
                    return true;
            }
            return true;
        }
    }

    internal class Wait : Task
    {
        public Wait(Ped ped, int timeoutSec)
        {
            _ped = ped;
            _timeoutSec = timeoutSec;
        }
        public override bool Execute()
        {
            GameFiber.Wait(_timeoutSec * 1000);

            return base.Execute();
        }
    }

    internal class DriveTo : Task
    {
        private readonly int _speed;
        private readonly VehicleDrivingFlags _flags;
        public readonly int _acceptedDistance;

        public DriveTo(Ped ped, Vector3 position, int drivingSpeed, VehicleDrivingFlags drivingFlags, int acceptedDistance, int timeoutSec)
        {
            _ped = ped;
            Position = position;
            _speed = drivingSpeed;
            _flags = drivingFlags;
            _acceptedDistance = acceptedDistance;
            _timeoutSec = timeoutSec;
        }

        public override bool Execute()
        {
            if (!_ped.IsInAnyVehicle(false) || ((_ped.CurrentVehicle.IsBoat || _ped.CurrentVehicle.Model.Name.ToUpper() == "SEASHARK") && !_ped.CurrentVehicle.IsInWater))
                return false;
            _task = _ped.Tasks.DriveToPosition(Position, _speed, _flags, _acceptedDistance);

            return base.Execute();
        }
    }

    internal class Chase : Task
    {
        private readonly Ped _target;

        public Chase(Ped ped, Ped target)
        {
            _ped = ped;
            _target = target;
        }
        public override bool Execute()
        {
            if (_ped.Exists() && _target.Exists())
                _ped.Tasks.ChaseWithGroundVehicle(_target);

            while (_ped.Exists() && _ped.IsAlive && _target.Exists())
            {
                GameFiber.Wait(500);
            }
            return true;
        }
    }

    internal class FollowInVehicle : Task
    {
        private readonly Ped _target;
        private readonly int _distance;
        private readonly int _flags;

        public FollowInVehicle(Ped ped, Ped target, int distance, int flags)
        {
            _ped = ped;
            _target = target;
            _distance = distance;
            _flags = flags;
        }

        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsInAnyVehicle(false) && _target.Exists())
            {
                NativeFunction.Natives.TASK_VEHICLE_FOLLOW(_ped, _ped.CurrentVehicle, _target, 100f, _flags, _distance);
                _ped.KeepTasks = true;

                while (_ped.Exists() && _ped.IsAlive && _target.Exists() && _target.IsInAnyVehicle(false))
                {
                    GameFiber.Wait(500);
                }

                return true;
            }
            return false;
        }
    }

    internal class WalkTo : Task
    {
        private readonly float _speed;
        public readonly float _acceptedDistance;
        private readonly bool _followNavMesh;
        private readonly bool _force;
        private readonly int _heading;
        private readonly Entity _EntityRelativePosition;

        public WalkTo(Ped ped, Vector3 position, float walkingSpeed, float acceptedDistance, bool followNavMesh, bool force, int heading, int timeoutSec)
        {
            _ped = ped;
            Position = position;
            _speed = walkingSpeed;
            _acceptedDistance = acceptedDistance;
            _followNavMesh = followNavMesh;
            _force = force;
            _heading = heading;
            _timeoutSec = timeoutSec;
        }
        public WalkTo(Ped ped, Vector3 position, Entity relativeTo, float walkingSpeed, float acceptedDistance, bool followNavMesh, bool force, int heading, int timeoutSec)
        {
            _ped = ped;
            Position = position;
            _speed = walkingSpeed;
            _acceptedDistance = acceptedDistance;
            _followNavMesh = followNavMesh;
            _force = force;
            _heading = heading;
            _timeoutSec = timeoutSec;
            _EntityRelativePosition = relativeTo;
        }

        public override bool Execute()
        {
            if (_ped.Exists())
            {
                if (_EntityRelativePosition != null)
                    Position = _EntityRelativePosition.GetOffsetPosition(Position);

                if (_followNavMesh)
                    _task = _ped.Tasks.FollowNavigationMeshToPosition(Position, _heading == 360 ? _ped.Heading : _heading, _speed, _acceptedDistance, _timeoutSec * 1000);
                else
                    _task = _ped.Tasks.GoStraightToPosition(Position, _speed, _heading == 360 ? _ped.Heading : _heading, 1, _timeoutSec * 1000);

                if (!base.Execute())
                    return false;

                if (_force)
                {
                    GameFiber.Wait(1000);
                    if (_ped.Exists() && _ped.IsAlive)
                    {
                        _ped.Position = Position;
                        _ped.Heading = _heading;
                    }
                }
                return true;
            }
            return false;
        }
    }

    internal class WalkToAiming : Task
    {
        private Entity _targetEntity;
        private readonly float _speed;
        public readonly float _acceptedDistance;
        private readonly bool _fireWeapon;
        private readonly FiringPattern _firingPattern;

        public WalkToAiming(Ped ped, Vector3 position, Entity targetEntity, float speed, float acceptedDistance, bool fireWeapon, FiringPattern firingPattern, int timeoutSec)
        {
            _ped = ped;
            Position = position;
            _targetEntity = targetEntity;
            _speed = speed;
            _acceptedDistance = acceptedDistance;
            _fireWeapon = fireWeapon;
            _firingPattern = firingPattern;
            _timeoutSec = timeoutSec;
        }

        public WalkToAiming(Ped ped, Vector3 position, float speed, float acceptedDistance, bool fireWeapon, FiringPattern firingPattern, int timeoutSec)
        {
            _ped = ped;
            Position = position;
            _targetEntity = null;
            _speed = speed;
            _acceptedDistance = acceptedDistance;
            _fireWeapon = fireWeapon;
            _firingPattern = firingPattern;
            _timeoutSec = timeoutSec;
        }

        public override bool Execute()
        {
            if (_ped.Exists())
            {
                bool foundEnnemy = true;
                if (_targetEntity == null || !_targetEntity.Exists())
                {
                    Ped[] enemies = Main.GetNearbyEnnemies(_ped.Position);
                    if (enemies.Length > 0 || (Game.LocalPlayer.Character.Exists() && Game.LocalPlayer.Character.IsAlive))
                        _targetEntity = enemies.Length > 0 ? enemies[MathHelper.GetRandomInteger(enemies.Length)] : Game.LocalPlayer.Character;
                    else
                        foundEnnemy = false;
                }

                if (foundEnnemy)
                    _task = _ped.Tasks.GoToWhileAiming(Position, _targetEntity, _acceptedDistance, _speed, _fireWeapon, _firingPattern);
                else
                    _task = _ped.Tasks.FollowNavigationMeshToPosition(Position, _ped.Heading, _speed, _acceptedDistance, _timeoutSec * 1000);

                return base.Execute();
            }
            return false;
        }
    }

    internal class EnterVehicle : Task
    {
        private readonly Vehicle _vehicle;
        private readonly int _seatIndex;
        private readonly float _speed;
        private readonly EnterVehicleFlags _flags;
        public EnterVehicle(Ped ped, Vehicle vehicle, int seatIndex, float speed, EnterVehicleFlags flags, int timeoutSec)
        {
            _ped = ped;
            _vehicle = vehicle;
            _seatIndex = seatIndex;
            _speed = speed;
            _flags = flags;
            _timeoutSec = timeoutSec;
        }

        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsAlive && _vehicle.Exists())
            {
                _ped.Tasks.EnterVehicle(_vehicle, _timeoutSec * 1000, (_seatIndex >= -1 ? _seatIndex : _vehicle.GetFreeSeatIndex() ?? -1), _speed, _flags).WaitForCompletion(_timeoutSec * 1000);
                return true;
            }
            return false;
        }
    }

    internal class ExitVehicle : Task
    {
        private readonly LeaveVehicleFlags _flags;
        public ExitVehicle(Ped ped, LeaveVehicleFlags flags, int timeoutSec)
        {
            _ped = ped;
            _flags = flags;
            _timeoutSec = timeoutSec;
        }

        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsAlive && _ped.IsInAnyVehicle(false))
            {
                _ped.Tasks.LeaveVehicle(_flags).WaitForCompletion(_timeoutSec * 1000);
                return true;
            }
            return false;
        }
    }

    internal class ClimbLadder : Task
    {
        private readonly Vector3 _endPosition;

        public ClimbLadder(Ped ped, Vector3 endPosition, int timeoutSec)
        {
            _ped = ped;
            _endPosition = endPosition;
            _timeoutSec = timeoutSec;
        }
        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsAlive)
            {
                _ped.Tasks.ClimbLadder().WaitForCompletion(_timeoutSec * 1000);
                if (_ped.Exists() && _ped.IsAlive && _ped.DistanceTo(_endPosition) > 1f)
                    _ped.Position = _endPosition;
                return true;
            }
            return false;
        }
    }
    internal class Climb : Task
    {
        public Climb(Ped ped, int timeoutSec)
        {
            _ped = ped;
            _timeoutSec = timeoutSec;
        }
        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsAlive)
            {
                _ped.Tasks.Climb().WaitForCompletion(_timeoutSec * 1000);
                return true;
            }
            return false;
        }
    }

    internal class TakePicture : Task
    {
        private readonly string _phoneModel;

        public TakePicture(Ped ped, Vector3 targetPosition, string phoneModel, int timeoutSec)
        {
            _ped = ped;
            Position = targetPosition;
            _phoneModel = phoneModel;
            _timeoutSec = timeoutSec;
        }

        public override bool Execute()
        {
            if (_ped.Exists() && _ped.IsAlive)
            {
                _ped.Face(Position);
                GameFiber.Wait(2000);
                Object phone = new Object(_phoneModel, _ped.GetOffsetPositionUp(-3));
                phone.AttachTo(_ped, _ped.GetBoneIndex(PedBoneId.LeftHand), new Vector3(0.15f, 0.05f, -0.02f), new Rotator(200, 30, 30));
                _ped.Tasks.PlayAnimation("cellphone@", "cellphone_photo_idle", 1f, AnimationFlags.UpperBodyOnly).WaitForCompletion(_timeoutSec * 1000);
                phone.Delete();

                return true;
            }
            return false;
        }
    }

    internal class AttachContainer : Task
    {
        private readonly Vehicle _handler;
        private readonly Object _container;

        public AttachContainer(Ped ped, Vehicle handler, Object container, int timeoutSec)
        {
            _ped = ped;
            _handler = handler;
            _container = container;
            _timeoutSec = timeoutSec;
        }
        public override bool Execute()
        {
            if (_handler.Exists() && _container.Exists())
            {
                _container.AttachTo(_handler, _handler.GetBoneIndex("frame_2"), new Vector3(0, 1.9f, -2.5f), new Rotator(0, 0, 90));
                return true;
            }
            return false;
        }
    }

    internal class DropContainer : Task
    {
        private readonly Object _container;

        public DropContainer(Ped ped, Object container, int timeoutSec)
        {
            _ped = ped;
            _container = container;
            _timeoutSec = timeoutSec;
        }
        public override bool Execute()
        {
            if (_container.Exists())
                _container.Detach();
            return true;
        }
    }
}

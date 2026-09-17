using ToaGame.Audio.Core;
namespace ToaGame.Audio.Interfaces;
public interface IFootstepSurfaceResolver { SurfaceType ResolveSurface(Vector3 position); }
public readonly record struct FootstepContext(EntityId Character,Vector3 Position,SurfaceType Surface,float Speed,bool Running,bool Jumping,bool Landing,Vector3 Forward = default,Vector3 Up = default);
public interface IFootstepSystem { void Trigger(FootstepContext context); }

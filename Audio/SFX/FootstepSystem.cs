using ToaGame.Audio.Core;
using ToaGame.Audio.Definitions;
using ToaGame.Audio.Interfaces;
namespace ToaGame.Audio.SFX;
public sealed class FootstepSystem:IFootstepSystem
{
 private readonly IAudioPlayer _player; private readonly Func<SurfaceType,AudioDefinition?> _definitions; private readonly Random _rng=new(); private string? _lastClip;
 public FootstepSystem(IAudioPlayer player,Func<SurfaceType,AudioDefinition?> definitions){_player=player;_definitions=definitions;}
 public void Trigger(FootstepContext c){
   if(c.Landing){Play(c,1.1f);return;}
   if(c.Speed<=.01f||c.Jumping)return;
   Play(c,c.Running?1.05f:1f);
 }
 private void Play(FootstepContext c,float multiplier){
   var d=_definitions(c.Surface)??_definitions(SurfaceType.Unknown); if(d is null||d.Clips.Count==0)return;
   var clips=d.Clips.Where(x=>!string.IsNullOrWhiteSpace(x)).Distinct(StringComparer.Ordinal).ToArray(); if(clips.Length==0)return;
   var choices=clips.Length>1?clips.Where(x=>x!=_lastClip).ToArray():clips; if(choices.Length==0)choices=clips;
   var clip=choices[_rng.Next(choices.Length)]; _lastClip=clip;
   var forward=c.Forward; var up=c.Up; if(forward.Equals(default(Vector3)))forward=new(0,0,1); if(up.Equals(default(Vector3)))up=new(0,1,0);
   _player.Play(d with {Clips=new[]{clip}},new AudioPlayRequest(new AudioTransform(c.Position,forward,up),multiplier,1f,null,c.Character,c.Surface.ToString()));
 }
}

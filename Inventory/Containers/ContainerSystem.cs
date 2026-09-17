using Game.Inventory.Interfaces;
namespace Game.Inventory.Containers;
public sealed class ContainerSystem
{
    private readonly Dictionary<string,IInventoryContainer> _containers=new();
    public bool Register(IInventoryContainer container){if(container is null||_containers.ContainsKey(container.ContainerId))return false;_containers.Add(container.ContainerId,container);return true;}
    public bool TryGet(string id,out IInventoryContainer container)=>_containers.TryGetValue(id,out container!);
    public bool Unregister(string id)=>_containers.Remove(id);
    public IReadOnlyCollection<IInventoryContainer> Containers => _containers.Values.ToArray();
}

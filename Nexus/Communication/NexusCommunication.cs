namespace Game.Nexus.Communication;
public sealed record NexusOrder(string Id,string IssuerId,string Instruction,int Priority,bool IsCritical,DateTimeOffset Timestamp=default);
public sealed class NexusCommunicationService
{
    private readonly Dictionary<string,NexusOrder> _orders=new(StringComparer.Ordinal);
    private readonly string _authorizedToaId;
    public IReadOnlyCollection<NexusOrder> Orders=>_orders.Values;
    public NexusCommunicationService(string authorizedToaId)
    {
        if(string.IsNullOrWhiteSpace(authorizedToaId))throw new ArgumentException("Authorized TOA id required.",nameof(authorizedToaId));
        _authorizedToaId=authorizedToaId;
    }
    public bool Receive(NexusOrder order)
    {
        if(order is null||string.IsNullOrWhiteSpace(order.Id)||string.IsNullOrWhiteSpace(order.IssuerId)||string.IsNullOrWhiteSpace(order.Instruction))return false;
        if(!string.Equals(order.IssuerId,_authorizedToaId,StringComparison.Ordinal))return false;
        if(order.Priority<0)return false;
        _orders[order.Id]=order;return true;
    }
    public bool TryGet(string id,out NexusOrder order)=>_orders.TryGetValue(id,out order!);
}

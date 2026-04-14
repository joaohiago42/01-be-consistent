// ============================================================
// EXEMPLO BOM: Servico com nomenclatura CONSISTENTE
// ============================================================
// Convencoes escolhidas (e seguidas em TODO lugar):
// - Idioma: ingles
// - Prefixo para queries: "Get"
// - Sufixo Async: sempre presente em metodos async
// - Formatacao: chaves na linha seguinte, espaco antes de parenteses
// - Log: sempre via ILogger injetado

namespace BeConsistent.Consistent;

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly ILogger _logger;

    public OrderService(IOrderRepository repository, ILogger logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving order {OrderId}", id);
        return await _repository.GetByIdAsync(id);
    }

    public async Task<List<Order>> GetByUserIdAsync(int userId)
    {
        _logger.LogInformation("Retrieving orders for user {UserId}", userId);
        return await _repository.GetByUserIdAsync(userId);
    }

    public async Task<Order?> GetMostRecentByUserIdAsync(int userId)
    {
        _logger.LogInformation("Retrieving most recent order for user {UserId}", userId);
        var orders = await _repository.GetByUserIdAsync(userId);
        return orders.MaxBy(o => o.CreatedAt);
    }

    public async Task<bool> CancelAsync(int orderId)
    {
        _logger.LogInformation("Cancelling order {OrderId}", orderId);
        var order = await _repository.GetByIdAsync(orderId);
        if (order == null)
            return false;

        order.Status = OrderStatus.Cancelled;
        await _repository.UpdateAsync(order);
        return true;
    }

    public async Task ProcessAsync(Order order)
    {
        _logger.LogInformation("Processing order {OrderId}", order.Id);
        order.Status = OrderStatus.Processing;
        await _repository.UpdateAsync(order);
    }
}

// Observe:
// - Todos os metodos async terminam com "Async"
// - Todos usam "Get" como prefixo para consultas
// - Todos logam via _logger (nunca Console.WriteLine)
// - Formatacao identica em todos os metodos
// - Idioma unico: ingles
// - Status usa enum, nao string magica
//
// Quem le este servico entra no "piloto automatico" — sabe exatamente
// o que esperar de cada metodo so pelo nome.

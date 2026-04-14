// ============================================================
// EXEMPLO RUIM: Servico com nomenclatura INCONSISTENTE
// ============================================================
// Problemas:
// 1. Mistura de idiomas (portugues e ingles)
// 2. Prefixos diferentes para operacoes similares (Get, Fetch, Buscar)
// 3. Sufixo Async inconsistente
// 4. Formatacao variavel (chaves, espacamento)

namespace BeConsistent.Inconsistent;

public class OrderService
{
    private readonly IOrderRepository _repository;
    private readonly ILogger _log; // "_log" aqui...

    public OrderService(IOrderRepository repository, ILogger logger)
    {
        _repository = repository;
        _log = logger;
    }

    // "Get" em ingles, com "Async" no nome
    public async Task<Order?> GetOrderAsync(int id)
    {
        _log.Info($"Buscando order {id}");
        return await _repository.GetById(id);
    }

    // "Fetch" — prefixo diferente para operacao similar!
    public async Task<List<Order>> fetchUserOrders(int userId)  // camelCase?!
    {
        return await _repository.GetByUserId(userId);
    }

    // Agora em portugues?!
    public async Task<Order> BuscarPedidoRecente(int userId)
    {
        var orders = await _repository.GetByUserId(userId);
        return orders.OrderByDescending(o => o.CreatedAt).First();
    }

    // Sem "Async" no nome, mas e async
    public async Task<bool> Cancel(int orderId)
    {
        var order = await _repository.GetById(orderId);
        if (order == null) return false;

        order.Status = "Cancelled";
        await _repository.Update(order);
        return true;
    }

    // Diferente de tudo: retorna void, usa outro estilo de log
    public void ProcessOrder(Order order){  // chave na mesma linha, sem espaco
        Console.WriteLine("Processing: " + order.Id);  // Console ao inves de _log
        order.Status = "Processing";
        _repository.Update(order);  // Nao usa await?! (sync vs async misturado)
    }
}

// Resumo dos problemas:
// - GetOrderAsync       -> prefixo "Get", sufixo "Async", ingles
// - fetchUserOrders     -> prefixo "fetch", camelCase, sem "Async"
// - BuscarPedidoRecente -> portugues, PascalCase, sem "Async"
// - Cancel              -> sem prefixo, sem "Async", ingles
// - ProcessOrder        -> formatacao diferente, Console ao inves de ILogger
//
// Quem le este servico precisa se "reconfigurar" a cada metodo.

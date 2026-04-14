// ============================================================
// EXEMPLO RUIM: Tratamento de erros INCONSISTENTE
// ============================================================
// Problemas:
// 1. Cada metodo trata "nao encontrado" de forma diferente
// 2. Quem chama nunca sabe o que esperar: exception? null? bool? string?
//
// Isso e o que acontece no codigo real (AreaProductionService vs SkidderPileService)

namespace BeConsistent.Inconsistent;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    // Abordagem 1: Retorna null se nao encontrar
    public async Task<Product?> GetById(int id)
    {
        var product = await _repository.FindById(id);
        if (product == null)
            return null;  // <-- retorna null

        return product;
    }

    // Abordagem 2: Lanca exception se nao encontrar
    public async Task<Product> GetByCode(string code)
    {
        var product = await _repository.FindByCode(code);
        if (product == null)
            throw new KeyNotFoundException($"Product with code '{code}' not found");  // <-- exception

        return product;
    }

    // Abordagem 3: Retorna booleano indicando sucesso
    public async Task<bool> Delete(int id)
    {
        var product = await _repository.FindById(id);
        if (product == null)
            return false;  // <-- retorna false

        await _repository.Remove(product);
        return true;
    }

    // Abordagem 4: Retorna string de erro
    public async Task<string> UpdatePrice(int id, decimal newPrice)
    {
        var product = await _repository.FindById(id);
        if (product == null)
            return "Product not found";  // <-- retorna string de erro?!

        product.Price = newPrice;
        await _repository.Update(product);
        return "OK";
    }
}

// Quem consome este servico precisa decorar o comportamento de cada metodo:
//   GetById     -> checo null
//   GetByCode   -> preciso de try/catch
//   Delete      -> checo bool
//   UpdatePrice -> comparo string?!
//
// Isso gera bugs. Alguem vai esquecer o try/catch ou o null check.

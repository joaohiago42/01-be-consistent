// ============================================================
// EXEMPLO BOM: Tratamento de erros CONSISTENTE
// ============================================================
// Convencao escolhida: metodos que buscam por ID lancam NotFoundException
// se o recurso nao existir. Quem chama SEMPRE sabe o que esperar.
//
// Alternativas validas (desde que consistentes):
// - Retornar null em todos (e documentar)
// - Usar Result<T> em todos
// - Usar Option<T> em todos
//
// O importante NAO e qual abordagem. E que seja a MESMA em todo lugar.

namespace BeConsistent.Consistent;

public class ProductService
{
    private readonly IProductRepository _repository;

    public ProductService(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<Product> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product == null)
            throw new NotFoundException(nameof(Product), id);

        return product;
    }

    public async Task<Product> GetByCodeAsync(string code)
    {
        var product = await _repository.GetByCodeAsync(code);
        if (product == null)
            throw new NotFoundException(nameof(Product), code);

        return product;
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id); // reutiliza — se nao existir, ja lanca exception
        await _repository.RemoveAsync(product);
    }

    public async Task UpdatePriceAsync(int id, decimal newPrice)
    {
        var product = await GetByIdAsync(id); // mesmo padrao
        product.Price = newPrice;
        await _repository.UpdateAsync(product);
    }
}

// Agora quem consome sabe:
// - Se o produto nao existe -> NotFoundException (SEMPRE)
// - Se a operacao deu certo -> nenhuma exception (SEMPRE)
//
// Uma unica regra para todo o servico. Zero surpresas.
//
// Compare com a versao inconsistente:
//   GetById     -> null
//   GetByCode   -> exception
//   Delete      -> bool
//   UpdatePrice -> string
// Impossivel de memorizar. Facil de gerar bugs.

# 1.1 Be Consistent (Seja Consistente)

> **Fase 1 — Escrevendo Codigo Limpo** | Roadmap: Software Design & Architecture

## O Conceito

Consistencia significa seguir **as mesmas convencoes** em todo o projeto. Se voce escolheu um padrao, aplique em todo lugar.

**Analogia:** Pense numa cidade onde todas as ruas seguem o mesmo padrao de numeracao e sinalizacao. Voce navega intuitivamente. Agora imagine cada bairro com seu proprio sistema — caos. Consistencia no codigo reduz a carga cognitiva de quem le.

## Onde Aplicar Consistencia

| Area                  | Exemplo Ruim                            | Exemplo Bom                          |
|-----------------------|-----------------------------------------|--------------------------------------|
| Nomes de metodos      | `GetUser`, `fetchOrder`, `buscar_item`  | `GetUser`, `GetOrder`, `GetItem`     |
| Sufixo Async          | `SaveAsync`, `Load`, `ProcessData`      | `SaveAsync`, `LoadAsync`, `ProcessAsync` |
| Tratamento de erros   | Exception aqui, null ali, Result acola  | Um padrao consistente em todo o projeto |
| Lingua                | `BuscarUsuario`, `GetVehicle`           | Tudo em ingles OU tudo em portugues  |
| Organizacao de pastas | Controller aqui, handler ali            | Mesma estrutura em todos os modulos  |

## Estrutura do Projeto

```
01-be-consistent/
  Inconsistent/           # Exemplos do que NAO fazer
    OrderService.cs       # Servico com nomenclatura inconsistente
    ProductService.cs     # Servico com tratamento de erro inconsistente
  Consistent/             # Os mesmos exemplos, reescritos de forma consistente
    OrderService.cs
    ProductService.cs
  README.md
```

## Exemplos Reais do Codigo de Trabalho (Aiko)

### Bom: Organizacao de Pastas Consistente
O `trackit-server` segue o mesmo padrao em todos os modulos:
```
Modules.*/
  Business/Contracts/Services/   -> Interfaces
  Business/Services/             -> Implementacoes
  Data/Contracts/Repositories/   -> Interfaces de repositorio
  Data/Model/                    -> Modelos de dados
```
Quando voce entra em qualquer modulo (Forestry, FuelIntegration, Vallourec), ja sabe onde cada coisa esta.

### Bom: Repositorio com Nomes Consistentes
`StandRepository.cs` — todos os metodos usam o prefixo `Get`:
```csharp
GetByCode(...)
GetAllByTrackItIds(...)
GetAllByCodes(...)
```

### Ruim: Mistura de Idiomas nos Nomes
Alguns servicos usam portugues, outros ingles:
```csharp
// Portugues
public async Task<BuscarAbastecimentosResponse> Buscar(...)
public async Task<AutenticarResponse> Autenticar(...)

// Ingles (no mesmo projeto!)
public Stand GetByCode(...)
public IEnumerable<FuelingEvent> GetAllByRange(...)
```

### Ruim: Tratamento de Erros Inconsistente
Servicos similares tratam "nao encontrado" de formas diferentes:
```csharp
// AreaProductionService: lanca exception
if (assignment == null)
    throw new ValidationException(nameof(assignmentId), "Invalid assignment id");

// SkidderPileService: retorna null
if (skidderPile == null) return null;
```
Quem le o codigo nunca sabe o que esperar — precisa verificar cada servico individualmente.

## Regra de Ouro

> **Nao importa QUAL padrao voce escolhe. Importa que voce SIGA o padrao escolhido.**
>
> PascalCase ou camelCase? Exceptions ou Result? Ingles ou portugues?
> Qualquer escolha e valida — desde que seja a mesma em todo o projeto.

## Checklist para Consistencia

- [ ] Todos os metodos seguem a mesma convencao de nomes?
- [ ] Metodos async tem (ou nao tem) sufixo `Async` de forma uniforme?
- [ ] O idioma e o mesmo em todo o projeto?
- [ ] Erros sao tratados da mesma forma em servicos similares?
- [ ] A estrutura de pastas se repete entre modulos?
- [ ] Formatacao (indentacao, chaves, espacos) e uniforme?

## Referencia
- Clean Code (Robert C. Martin) — Cap. 1 e 2
- [Roadmap.sh — Clean Code](https://roadmap.sh/software-design-architecture)

# 1.1 Be Consistent (Seja Consistente)

> **Fase 1 — Escrevendo Código Limpo** | Roadmap: Software Design & Architecture

## O Conceito

Consistência significa seguir **as mesmas convenções** em todo o projeto. Se você escolheu um padrão, aplique em todo lugar.

**Analogia:** Pense numa cidade onde todas as ruas seguem o mesmo padrão de numeração e sinalização. Você navega intuitivamente. Agora imagine cada bairro com seu próprio sistema — caos. Consistência no código reduz a carga cognitiva de quem lê.

## Onde Aplicar Consistência

| Área                  | Exemplo Ruim                            | Exemplo Bom                          |
|-----------------------|-----------------------------------------|--------------------------------------|
| Nomes de métodos      | `GetUser`, `fetchOrder`, `buscar_item`  | `GetUser`, `GetOrder`, `GetItem`     |
| Sufixo Async          | `SaveAsync`, `Load`, `ProcessData`      | `SaveAsync`, `LoadAsync`, `ProcessAsync` |
| Tratamento de erros   | Exception aqui, null ali, Result acolá  | Um padrão consistente em todo o projeto |
| Língua                | `BuscarUsuario`, `GetVehicle`           | Tudo em inglês OU tudo em português  |
| Organização de pastas | Controller aqui, handler ali            | Mesma estrutura em todos os módulos  |

## Estrutura do Projeto

```text
01-be-consistent/
  Inconsistent/           # Exemplos do que NÃO fazer
    OrderService.cs       # Serviço com nomenclatura inconsistente
    ProductService.cs     # Serviço com tratamento de erro inconsistente
  Consistent/             # Os mesmos exemplos, reescritos de forma consistente
    OrderService.cs
    ProductService.cs
  README.md
```

## Exemplos Reais do Código de Trabalho (Aiko)

### Bom: Organização de Pastas Consistente

O `trackit-server` segue o mesmo padrão em todos os módulos:

```text
Modules.*/
  Business/Contracts/Services/   -> Interfaces
  Business/Services/             -> Implementações
  Data/Contracts/Repositories/   -> Interfaces de repositório
  Data/Model/                    -> Modelos de dados
```

Quando você entra em qualquer módulo (Forestry, FuelIntegration, Vallourec), já sabe onde cada coisa está.

### Bom: Repositório com Nomes Consistentes

`StandRepository.cs` — todos os métodos usam o prefixo `Get`:

```csharp
GetByCode(...)
GetAllByTrackItIds(...)
GetAllByCodes(...)
```

### Ruim: Mistura de Idiomas nos Nomes

Alguns serviços usam português, outros inglês:

```csharp
// Português
public async Task<BuscarAbastecimentosResponse> Buscar(...)
public async Task<AutenticarResponse> Autenticar(...)

// Inglês (no mesmo projeto!)
public Stand GetByCode(...)
public IEnumerable<FuelingEvent> GetAllByRange(...)
```

### Ruim: Tratamento de Erros Inconsistente

Serviços similares tratam "não encontrado" de formas diferentes:

```csharp
// AreaProductionService: lança exception
if (assignment == null)
    throw new ValidationException(nameof(assignmentId), "Invalid assignment id");

// SkidderPileService: retorna null
if (skidderPile == null) return null;
```

Quem lê o código nunca sabe o que esperar — precisa verificar cada serviço individualmente.

## Regra de Ouro

> **Não importa QUAL padrão você escolhe. Importa que você SIGA o padrão escolhido.**
>
> PascalCase ou camelCase? Exceptions ou Result? Inglês ou português?
> Qualquer escolha é válida — desde que seja a mesma em todo o projeto.

## Checklist para Consistência

- [ ] Todos os métodos seguem a mesma convenção de nomes?
- [ ] Métodos async têm (ou não têm) sufixo `Async` de forma uniforme?
- [ ] O idioma é o mesmo em todo o projeto?
- [ ] Erros são tratados da mesma forma em serviços similares?
- [ ] A estrutura de pastas se repete entre módulos?
- [ ] Formatação (indentação, chaves, espaços) é uniforme?

## Referência

- Clean Code (Robert C. Martin) — Cap. 1 e 2
- [Roadmap.sh — Clean Code](https://roadmap.sh/software-design-architecture)

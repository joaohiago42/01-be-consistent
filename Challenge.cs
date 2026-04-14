// ============================================================
// DESAFIO 1.1 — Be Consistent
// ============================================================
// Este serviço de notificações tem vários problemas de consistência.
// Sua missão: refatore para que TUDO siga o MESMO padrão.
//
// Dicas:
// - Escolha UM idioma e aplique em todo lugar
// - Escolha UM prefixo para operações de busca
// - Escolha UM padrão para sufixo Async
// - Escolha UM estilo de tratamento de erro
// - Escolha UM estilo de log
//
// Crie o arquivo ChallengeSolved.cs com sua solução.

namespace BeConsistent.Challenge;

public class NotificationService
{
    private readonly INotificationRepository _repo;
    private readonly ILogger _log;

    public NotificationService(INotificationRepository repo, ILogger logger)
    {
        _repo = repo;
        _log = logger;
    }

    // Busca notificações não lidas
    public async Task<List<Notification>> GetUnreadAsync(int userId)
    {
        _log.Info($"Getting unread for {userId}");
        return await _repo.GetByUserAndStatus(userId, "unread");
    }

    // Busca todas
    public async Task<List<Notification>> fetchAll(int userId)
    {
        Console.WriteLine("Fetching all notifications");
        return await _repo.GetByUser(userId);
    }

    public async Task<Notification> BuscarPorId(int id)
    {
        var notif = await _repo.FindById(id);
        if (notif == null)
            throw new Exception("Notificação não encontrada");
        return notif;
    }

    public async Task<bool> MarkRead(int notificationId)
    {
        var n = await _repo.FindById(notificationId);
        if (n == null)
            return false;

        n.Status = "read";
        await _repo.Update(n);
        return true;
    }

    public async Task Delete(int id)
    {
        var notification = await _repo.FindById(id);
        if (notification == null)
            return;

        _repo.Remove(notification);
    }

    public async Task<int> ContarNaoLidas(int userId)
    {
        var unread = await _repo.GetByUserAndStatus(userId, "unread");
        return unread.Count;
    }
}

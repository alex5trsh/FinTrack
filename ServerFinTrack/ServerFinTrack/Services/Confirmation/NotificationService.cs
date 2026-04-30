using ServerFinTrack.Models.Enums;

namespace ServerFinTrack.Services.Confirmation
{
    public class NotificationService
    {
        private readonly ConfirmationService _confirmationService;
        private readonly EmailService _emailService;

        public NotificationService(ConfirmationService confirmationService, EmailService emailService)
        {
            _confirmationService = confirmationService;
            _emailService = emailService;
        }

        public async Task SendEmailConfirmationAsync(int userId, string email)
        {
            var code = await _confirmationService
                .CreateCodeAsync(userId, ConfirmationType.EmailConfirmation, null);

            await _emailService.SendAsync(
                email,
                "Подтверждение почты",
                $"Чтобы завершить регистрацию, введите код подтверждения:\n{code}\n" +
                $"Если это были не вы — просто проигнорируйте письмо."
            );
        }

        public async Task SendPasswordResetAsync(int userId, string email)
        {
            var code = await _confirmationService
                .CreateCodeAsync(userId, ConfirmationType.PasswordReset, null);

            await _emailService.SendAsync(
                email,
                "Сброс пароля",
                $"Чтобы сбросить пароль, введите код подтверждения:\n{code}\n" +
                $"Если это были не вы — просто проигнорируйте письмо."
            );
        }

        public async Task SendFamilyInviteAsync(int userId, int familyId, string email)
        {
            var code = await _confirmationService
                .CreateCodeAsync(userId, ConfirmationType.FamilyInvite, familyId);

            await _emailService.SendAsync(
                email,
                "Приглашение в семью",
                $"Вас пригласили в семью, для присоединения введите код подтверждения:\n{code}\n" +
                $"Если это были не вы — просто проигнорируйте письмо."
            );
        }
    }
}

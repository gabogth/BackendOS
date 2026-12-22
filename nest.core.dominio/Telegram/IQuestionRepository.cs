using System;
using System.Collections.Generic;
using System.Text;

namespace nest.core.dominio.Telegram
{
    public interface IQuestionRepository
    {
        Task AskQuestion(long chatId, string tittle, List<string> questions, CancellationToken cancellationToken);
        Task ShowMessage(long chatId, string tittle, CancellationToken cancellationToken);
    }
}

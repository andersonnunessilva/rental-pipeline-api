using Domain.Enums;
using Domain.Exceptions;

namespace Domain.Entities;

public class RentalProposal
{
    public Guid Id { get; set; }
    public Guid PropertyId { get; set; }
    public Guid CustomerId { get; set; }
    public Property Property { get; set; } = null!;

    public ProposalStatus Status { get; private set; } = ProposalStatus.Nova;

    public List<ProposalHistory> History { get; set; } = new();

    public void UpdateStatus(ProposalStatus newStatus)
    {
        ValidateTransition(newStatus);

        History.Add(new ProposalHistory(Status, newStatus));
        Status = newStatus;
    }


    private void ValidateTransition(ProposalStatus newStatus)
    {
        var allowed = new Dictionary<ProposalStatus, ProposalStatus[]>
        {
            { ProposalStatus.Nova, new[] { ProposalStatus.AnaliseCredito, ProposalStatus.Cancelada } },
            { ProposalStatus.AnaliseCredito, new[] { ProposalStatus.ContratoEmitido, ProposalStatus.Reprovada } },
            { ProposalStatus.ContratoEmitido, new[] { ProposalStatus.Assinado } },
            { ProposalStatus.Assinado, new[] { ProposalStatus.Ativo } }
        };

        if (Status == ProposalStatus.Ativo ||
            Status == ProposalStatus.Reprovada ||
            Status == ProposalStatus.Cancelada)
        {
            throw new Exception("Estado final não permite alteração");
        }

        if (!allowed.ContainsKey(Status) || !allowed[Status].Contains(newStatus))
        {
            throw new BusinessException($"Transição inválida de {Status} para {newStatus}");
        }
            
    }
}
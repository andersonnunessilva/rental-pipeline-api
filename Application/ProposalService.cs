using Domain.Entities;
using Domain.Enums;
using Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Application;

public class ProposalService
{
    private readonly AppDbContext _context;

    public ProposalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RentalProposal> CreateProposal(Guid propertyId, Guid customerId)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var property = await _context.Properties
            .FromSqlRaw("SELECT * FROM \"Properties\" WHERE \"Id\" = {0} FOR UPDATE", propertyId)
            .FirstOrDefaultAsync();

        if (property == null)
            throw new Exception("Imóvel não encontrado");

        if (property.Status != PropertyStatus.Disponivel)
            throw new Exception("Imóvel não está disponível");

        property.Status = PropertyStatus.EmNegociacao;

        await _context.SaveChangesAsync();

        var proposal = new RentalProposal
        {
            PropertyId = propertyId,
            CustomerId = customerId
        };

        _context.Proposals.Add(proposal);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return proposal;
    }

    public async Task<RentalProposal> UpdateStatus(Guid proposalId, ProposalStatus newStatus)
    {
        var proposal = await _context.Proposals
            .Include(p => p.Property)
            .FirstOrDefaultAsync(p => p.Id == proposalId);

        if (proposal == null)
            throw new Exception("Proposta não encontrada");

        proposal.UpdateStatus(newStatus);

        // 🔥 regra automática do imóvel
        if (newStatus == ProposalStatus.Ativo)
            proposal.Property.Status = PropertyStatus.Alugado;

        if (newStatus == ProposalStatus.Reprovada || newStatus == ProposalStatus.Cancelada)
            proposal.Property.Status = PropertyStatus.Disponivel;

        await _context.SaveChangesAsync();

        return proposal;
    }
}
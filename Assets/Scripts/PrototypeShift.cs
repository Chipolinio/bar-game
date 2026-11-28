using System;
using System.Collections.Generic;

public enum PrototypeShiftPhase
{
    Playing,
    ServeResult,
    Supply,
    SupplyClearing,
    Finished
}

public enum PrototypeShiftOutcome
{
    None,
    Victory,
    Defeat
}

public sealed class PrototypeCustomer
{
    public PrototypeOrder Order { get; }
    public int Patience { get; internal set; }
    public bool IsActive { get; internal set; }

    internal PrototypeCustomer(PrototypeOrder order, int patience)
    {
        Order = order;
        Patience = patience;
        IsActive = true;
    }
}

public sealed class PrototypeShift
{
    private readonly List<PrototypeCustomer> customers;
    private readonly int targetRevenue;

    public IReadOnlyList<PrototypeCustomer> Customers { get; }
    public PrototypeShiftPhase Phase { get; private set; }
    public PrototypeShiftOutcome Outcome { get; private set; }
    public int Balance { get; private set; }
    public int Revenue { get; private set; }
    public int TargetRevenue => targetRevenue;
    public int Reputation { get; private set; }
    public int ServeCount { get; private set; }

    public PrototypeShift(int initialBalance = 20, int initialReputation = 5,
        int targetRevenue = 45, int initialPatience = 3)
    {
        if (initialBalance < 0 || initialReputation <= 0 || targetRevenue < 0 || initialPatience <= 0)
            throw new ArgumentOutOfRangeException("Invalid initial shift values.");

        Balance = initialBalance;
        Reputation = initialReputation;
        this.targetRevenue = targetRevenue;
        customers = new List<PrototypeCustomer>
        {
            new PrototypeCustomer(PrototypeOrder.Daiquiri, initialPatience),
            new PrototypeCustomer(PrototypeOrder.Flavor, initialPatience),
            new PrototypeCustomer(PrototypeOrder.Creative, initialPatience)
        };
        Customers = customers.AsReadOnly();
        Phase = PrototypeShiftPhase.Playing;
    }

    public bool TryServe(int customerIndex, PrototypeMixture drink, out PrototypeOrderResult result)
    {
        result = null;
        if (!CanActOn(customerIndex) || drink == null || !drink.IsLiquid)
            return false;

        var customer = customers[customerIndex];
        result = PrototypeOrderEvaluator.Evaluate(customer.Order, drink);
        customer.IsActive = false;
        Balance += result.TotalPayment;
        Revenue += result.TotalPayment;
        Reputation = Math.Max(0, Reputation + result.ReputationChange);
        ServeCount++;
        AdvancePatience();

        if (Reputation == 0)
        {
            Outcome = PrototypeShiftOutcome.Defeat;
            Phase = PrototypeShiftPhase.Finished;
        }
        else
        {
            if (AllCustomersGone())
                Outcome = Revenue >= targetRevenue ? PrototypeShiftOutcome.Victory : PrototypeShiftOutcome.Defeat;
            Phase = PrototypeShiftPhase.ServeResult;
        }
        return true;
    }

    public bool TryRefuse(int customerIndex)
    {
        if (!CanActOn(customerIndex))
            return false;

        customers[customerIndex].IsActive = false;
        Reputation = Math.Max(0, Reputation - 1);
        AdvancePatience();

        if (Reputation == 0 || AllCustomersGone())
        {
            Outcome = Reputation > 0 && Revenue >= targetRevenue
                ? PrototypeShiftOutcome.Victory : PrototypeShiftOutcome.Defeat;
            Phase = PrototypeShiftPhase.Finished;
        }
        return true;
    }

    public bool TryDiscard()
    {
        if (Phase != PrototypeShiftPhase.Playing && Phase != PrototypeShiftPhase.SupplyClearing) return false;
        if (Balance > 0) Balance--;
        return true;
    }

    public bool ContinueAfterServe()
    {
        if (Phase != PrototypeShiftPhase.ServeResult)
            return false;

        Phase = Outcome == PrototypeShiftOutcome.None
            ? PrototypeShiftPhase.Supply : PrototypeShiftPhase.Finished;
        return true;
    }

    public bool BeginSupplyClearing()
    {
        if (Phase != PrototypeShiftPhase.Supply) return false;
        Phase = PrototypeShiftPhase.SupplyClearing;
        return true;
    }

    public bool ReturnToSupply()
    {
        if (Phase != PrototypeShiftPhase.SupplyClearing) return false;
        Phase = PrototypeShiftPhase.Supply;
        return true;
    }

    public bool ResolveSupply()
    {
        if (Phase != PrototypeShiftPhase.Supply)
            return false;

        Phase = PrototypeShiftPhase.Playing;
        return true;
    }

    private bool CanActOn(int index)
    {
        return Phase == PrototypeShiftPhase.Playing && index >= 0 &&
            index < customers.Count && customers[index].IsActive;
    }

    private void AdvancePatience()
    {
        foreach (var customer in customers)
        {
            if (!customer.IsActive)
                continue;

            customer.Patience--;
            if (customer.Patience == 0)
            {
                customer.IsActive = false;
                Reputation = Math.Max(0, Reputation - 1);
            }
        }
    }

    private bool AllCustomersGone()
    {
        foreach (var customer in customers)
            if (customer.IsActive) return false;
        return true;
    }
}

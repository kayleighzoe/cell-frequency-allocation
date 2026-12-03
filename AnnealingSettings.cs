namespace FreqPlan;

public record AnnealingSettings(int Seed = 42, int Restarts = 16, int Sweeps = 150, int Patience = 3);
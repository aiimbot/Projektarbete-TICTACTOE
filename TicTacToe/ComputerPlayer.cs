public class ComputerPlayer : IPlayer
{
    private readonly IStrategy[] strategies;

    public ComputerPlayer(IStrategy[] strategies)
    {
        this.strategies = strategies;
    }

    public int ChooseMove(Board board, List<int> validMoves)
    {
        foreach (IStrategy strategy in strategies)
        {
            // FALL #2:

            // VAD: Subtypspolymorfism och beroendeinjektion genom IStrategy.

            // HUR: LineCompletion provar varje drag på en kopia av
            // brädet och RandomChoice slumpar. Strategierna injiceras
            // som en lista i konstruktorn och provas i ordning.
            
            // VARFÖR: Svårighetsgraden bestäms av vilken lista som
            // skickas in. Lätt, medel och svår är samma klass med
            // olika strategier, och nya strategier kan läggas till
            // utan att ComputerPlayer ändras.
            int? move = strategy.FindMove(board, validMoves);

            if (move != null)
            {
                return move.Value;
            }
        }

        throw new InvalidOperationException("Ingen strategi hittade drag.");
    }
}
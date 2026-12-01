public class TurnOrder
{
    private readonly IPlayer[] players;
    private readonly Mark[] marks;
    private int turn;

    public TurnOrder(IPlayer[] players, Mark[] marks, Random random)
    {
        this.players = players;
        this.marks = marks;
        turn = random.Next(players.Length);
    }

    public Mark PlayTurn(Board board, Ruleset rules)
    {
        Mark mark = marks[turn % marks.Length];
        List<int> moves = rules.ListValidMoves(board);
        // FALL #1:

        // VAD: subtypspolymorfism och beroendeinjektion genom IPlayer.

        // HUR: HumanPlayer, ComputerPlayer och ThinkingPlayer har varsin ChooseMove.
        // HumanPlayer läser konsolinmatning, datorn använder
        // sina strategier och ThinkingPlayer väntar först. Spelarna
        // injiceras i TurnOrder genom konstruktorn.

        // VARFÖR: TurnOrder anropar ChooseMove utan att veta vilken
        // sorts spelare det är. Nya spelartyper och kombinationer
        // kräver därför ingen ändring här.
        int move = players[turn % players.Length].ChooseMove(board, moves);
        // FALL #3:

        // VAD: Arv och beroendeinjektion genom Ruleset.

        // HUR: GravityRuleset och VanishingRuleset ärver IsWinner
        // och IsDraw och skriver över Place. Gravity låter märket
        // falla och Vanishing tar bort det äldsta. Regelsetet
        // injiceras i Game och skickas vidare hit.

        // VARFÖR: Vinst och oavgjort skrivs en gång i basklassen
        // och ett nytt spelläge blir en ny subklass utan ändringar
        // i Game eller TurnOrder.
        rules.Place(board, move, mark);
        turn++;
        return mark;
    }
}
public class CartaoDebito
{

    public CartaoDebito()
    {
        Bandeira = "Visa";
        Bandeira = "MinhaBandeira";
        Bandeira = BandeiraCartao.MasterCard;
    }

public string Numero { get; set; }
public string Portador { get; set; }
public string BancoEmissor { get; set; }
public string CVV { get; set; }
public BandeiraCartao Bandeira { get; set; }
public DateTime Vencimento { get; set; }

}

public enum BandeiraCartao
{
    Visa,
    MasterCard,
    AmericanExpress,
    Elo,
    Hipercard
}
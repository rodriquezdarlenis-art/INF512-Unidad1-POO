public class CuentaBancaria
{
    private double saldo;
    public string Titular { get; set; }

    public CuentaBancaria(string titular, double saldoInicial)
    {
        Titular = titular;
        saldo = saldoInicial;
    }

    public void Depositar(double monto)
    {
        saldo += monto;
    }

    public double ConsultarSaldo()
    {
        return saldo;
    }
}

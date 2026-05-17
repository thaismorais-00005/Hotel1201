namespace Hotel1201.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();
    }

    private void Sobre_Tapped(object sender, TappedEventArgs e)
    {
        Navigation.PushAsync(new Sobre());
    }
}
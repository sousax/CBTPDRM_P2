using P02.Models;

namespace P02.Views;

public partial class LivroFormPage : ContentPage
{
    private Livro _livro;

    public LivroFormPage()
    {
        InitializeComponent();
    }

    public LivroFormPage(Livro livro) : this()
    {
        _livro = livro;

        if (_livro != null)
        {
            NomeEntry.Text = _livro.Nome;
            AutorEntry.Text = _livro.Autor;
            EmailEntry.Text = _livro.EmailAutor;
            IsbnEntry.Text = _livro.ISBN;
        }
    }

    private async void Salvar_Clicked(object sender, EventArgs e)
    {
        if (_livro == null)
            _livro = new Livro();

        _livro.Nome = NomeEntry.Text;
        _livro.Autor = AutorEntry.Text;
        _livro.EmailAutor = EmailEntry.Text;
        _livro.ISBN = IsbnEntry.Text;

        await App.Database.SaveLivroAsync(_livro);
        
        if (Navigation.NavigationStack.Count > 1)
        {
            await Navigation.PopAsync();
        }
        else
        {
            // Clear form
            _livro = null;
            NomeEntry.Text = string.Empty;
            AutorEntry.Text = string.Empty;
            EmailEntry.Text = string.Empty;
            IsbnEntry.Text = string.Empty;

            // Navigate to List
            await Shell.Current.GoToAsync("//LivrosPage");
        }
    }
}

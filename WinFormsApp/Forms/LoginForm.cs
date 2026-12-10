
using project.BusinessLayer.Businesses.Abstract;
using project.BusinessLayer.Dtos;
using WinFormsApp.Forms;

namespace WinFormsApp;

public partial class LoginForm : Form
{
    // لایه نمایش فقط Interface لایه Business را می شناسد
    private readonly IAuthBusiness _authBusiness;

    public LoginForm(IAuthBusiness authBusiness)
    {
        InitializeComponent();
        _authBusiness = authBusiness;
    }

    private void loginButton_Click(object sender, EventArgs e)
    {
        string username = userNameTextBox.Text;
        string password = passwordTextBox.Text;

        LoginResultDto result = _authBusiness.Login(username, password);

        if (result.Success)
        {
            Hide();

            LayOutForm layoutForm = Program.ResolveForm<LayOutForm>();
            layoutForm.FormClosed += (_, _) => Close();
            layoutForm.Show();
        }
        else
        {
            MessageBox.Show(result.Message);
            userNameTextBox.Text = string.Empty;
            passwordTextBox.Text = string.Empty;
        }
    }
}

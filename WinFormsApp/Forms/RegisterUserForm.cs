using project.BusinessLayer.Businesses.Abstract;
using project.BusinessLayer.Dtos;
using project.DataLayer.Models;

namespace WinFormsApp.Forms;

public partial class RegisterUserForm : Form
{
    // فرم فقط Interface لایه Business را می شناسد
    private readonly IStudentBusiness _studentBusiness;

    private Student? currentStudentForUpdate;

    public RegisterUserForm(IStudentBusiness studentBusiness)
    {
        InitializeComponent();

        _studentBusiness = studentBusiness;

        // نمایش اطلاعات دانشجویان هنگام باز شدن فرم
        LoadStudents();
    }

    private void LoadStudents()
    {
        userDataGridView.DataSource = _studentBusiness.GetStudents();
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
    }

    private void createUserButton_Click(object sender, EventArgs e)
    {
        try
        {
            RegisterStudentByAdminDto dto = new RegisterStudentByAdminDto()
            {
                name = firstNameTextBox.Text,
                lastName = lastNameTextBox.Text,
                mobile = mobileTextBox.Text,
                nationalCode = nationalCodeTextBox.Text,
                birthDate = birthDateTimePicker.Value,
            };

            bool isSuccess = _studentBusiness.RegisterByAdmin(dto);

            if (!isSuccess)
            {
                MessageBox.Show("اطلاعات وارد شده معتبر نمی باشد. لطفا نام، نام خانوادگی و شماره همراه را بررسی نمایید.");
                return;
            }

            LoadStudents();
            ResetForm();
        }
        catch (Exception)
        {
            MessageBox.Show("خطایی رخ داده است.");
        }
    }

    private void showByMockButton_Click_1(object sender, EventArgs e)
    {
        userDataGridView.DataSource = _studentBusiness.LoadStudentMockData();
    }

    private void searchUserButton_Click(object sender, EventArgs e)
    {
    }

    private void userDataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var row = userDataGridView.Rows[e.RowIndex];

        int id = Convert.ToInt32(row.Cells["Id"].Value);

        currentStudentForUpdate = _studentBusiness.GetById(id);

        if (currentStudentForUpdate is null)
        {
            MessageBox.Show("اطلاعات کاربر مورد نظر یافت نشد.");
            return;
        }

        firstNameTextBox.Text = currentStudentForUpdate.Name;
        lastNameTextBox.Text = currentStudentForUpdate.LastName;
        mobileTextBox.Text = currentStudentForUpdate.MobileNumber;
        nationalCodeTextBox.Text = currentStudentForUpdate.NationalCode;

        birthDateTimePicker.Value =
            currentStudentForUpdate.BirthDate == DateTime.MinValue
                ? DateTime.Now
                : currentStudentForUpdate.BirthDate;
    }

    private void updateStudentButton_Click(object sender, EventArgs e)
    {
        if (currentStudentForUpdate is null)
        {
            MessageBox.Show("لطفا کاربری را جهت ویرایش انتخاب نمایید.");
            return;
        }

        UpdateStudentDto dto = new UpdateStudentDto()
        {
            LastName = lastNameTextBox.Text,
            Name = firstNameTextBox.Text,
            UserId = currentStudentForUpdate.Id,
        };

        bool isSuccess = _studentBusiness.Update(dto);

        if (isSuccess)
        {
            MessageBox.Show("اطلاعات با موفقیت ویرایش شد.");
            LoadStudents();
            ResetForm();
        }
        else
        {
            MessageBox.Show("ویرایش اطلاعات با مشکل مواجه شد.");
        }
    }

    private void deleteUserButton_Click(object sender, EventArgs e)
    {
        if (currentStudentForUpdate is null)
        {
            MessageBox.Show("لطفا کاربری را جهت حذف انتخاب نمایید.");
            return;
        }

        bool isSuccess = _studentBusiness.HardDelete(currentStudentForUpdate.Id);

        if (isSuccess)
        {
            MessageBox.Show("اطلاعات با موفقیت حذف شد.");
            LoadStudents();
            ResetForm();
        }
        else
        {
            MessageBox.Show("حذف اطلاعات با مشکل مواجه شد.");
        }
    }

    private void ResetForm()
    {
        currentStudentForUpdate = null;

        firstNameTextBox.Text = string.Empty;
        lastNameTextBox.Text = string.Empty;
        mobileTextBox.Text = string.Empty;
        nationalCodeTextBox.Text = string.Empty;
        birthDateTimePicker.Value = DateTime.Now;
    }

    private void label2_Click(object sender, EventArgs e)
    {
    }
    private void softDeleteUserButton_Click(object sender, EventArgs e)
    {
        if (currentStudentForUpdate is null)
        {
            MessageBox.Show("لطفا کاربری را جهت حذف انتخاب نمایید.");
            return;
        }

        bool isSuccess = _studentBusiness.SoftDelete(currentStudentForUpdate.Id);

        if (isSuccess)
        {
            MessageBox.Show("اطلاعات با موفقیت حذف شد.");
            LoadStudents();
            ResetForm();
        }
        else
        {
            MessageBox.Show("حذف اطلاعات با مشکل مواجه شد.");
        }
    }
}


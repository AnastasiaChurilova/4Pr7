using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PhoneFormatterGUI.Core;

namespace PhoneFormatterGUI;

public class MainForm : Form
{
    private readonly IPhoneNumberFormatter _formatter = new PhoneNumberFormatter();

    private TextBox txtInput = null!;
    private Button btnFormat = null!;
    private Button btnClear = null!;
    private Button btnReport = null!;
    private ListBox lstResults = null!;
    private Label lblStatus = null!;

    private readonly List<string> _results = new();

    public MainForm()
    {
        Text = "PhoneNumberFormatter — Системное тестирование (ЛР7)";
        Width = 720;
        Height = 520;
        StartPosition = FormStartPosition.CenterScreen;

        txtInput = new TextBox { Left = 20, Top = 20, Width = 520, PlaceholderText = "Введите телефонный номер..." };
        Controls.Add(txtInput);

        btnFormat = new Button { Left = 550, Top = 18, Width = 130, Height = 28, Text = "Форматировать" };
        btnFormat.Click += BtnFormat_Click;
        Controls.Add(btnFormat);

        btnClear = new Button { Left = 20, Top = 60, Width = 130, Height = 28, Text = "Очистить" };
        btnClear.Click += (_, _) => { txtInput.Clear(); lstResults.Items.Clear(); _results.Clear(); lblStatus.Text = "Готово"; };
        Controls.Add(btnClear);

        btnReport = new Button { Left = 160, Top = 60, Width = 160, Height = 28, Text = "Сформировать отчёт" };
        btnReport.Click += BtnReport_Click;
        Controls.Add(btnReport);

        lstResults = new ListBox { Left = 20, Top = 100, Width = 660, Height = 320 };
        Controls.Add(lstResults);

        lblStatus = new Label { Left = 20, Top = 440, Width = 660, Height = 30, Text = "Готово" };
        Controls.Add(lblStatus);
    }

    private void BtnFormat_Click(object? sender, EventArgs e)
    {
        try
        {
            var input = txtInput.Text;
            var formatted = _formatter.Format(input);
            _results.Add(formatted);
            lstResults.Items.Add(formatted);
            lblStatus.Text = "Успешно отформатировано";
            txtInput.Clear();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            lblStatus.Text = "Ошибка ввода";
        }
    }

    private void BtnReport_Click(object? sender, EventArgs e)
    {
        if (_results.Count == 0)
        {
            lblStatus.Text = "Список номеров пуст.";
            MessageBox.Show("Список номеров пуст.", "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var report = $"Отчёт: всего {_results.Count}, успешно отформатировано {_results.Count}.";
        lblStatus.Text = report;
        MessageBox.Show(report, "Отчёт", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

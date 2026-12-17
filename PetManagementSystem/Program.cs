using PetManagementSystem.GUI;
using PetManagementSystem.Models;

namespace PetManagementSystem;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new PawCareApplicationContext());
    }
}

internal sealed class PawCareApplicationContext : ApplicationContext
{
    private frmLogin? _loginForm;
    private Form? _workspace;

    public PawCareApplicationContext()
    {
        ShowLogin();
    }

    private void ShowLogin()
    {
        _loginForm = new frmLogin();
        _loginForm.FormClosed += LoginFormClosed;
        _loginForm.Show();
    }

    private void LoginFormClosed(object? sender, FormClosedEventArgs e)
    {
        if (_loginForm?.DialogResult != DialogResult.OK || !CurrentSession.IsAuthenticated)
        {
            ExitThread();
            return;
        }

        _loginForm.FormClosed -= LoginFormClosed;
        _loginForm.Dispose();
        _loginForm = null;

        var workspace = CurrentSession.IsCustomer ? (Form)new frmCustomerPortal() : new frmMain();
        _workspace = workspace;
        if (workspace is frmMain staffWorkspace)
            staffWorkspace.LogoutRequested += LogoutRequested;
        if (workspace is frmCustomerPortal customerWorkspace)
            customerWorkspace.LogoutRequested += LogoutRequested;
        workspace.FormClosed += WorkspaceClosed;
        workspace.Show();
    }

    private void LogoutRequested(object? sender, EventArgs e)
    {
        if (_workspace is null) return;
        _workspace.FormClosed -= WorkspaceClosed;
        _workspace.Close();
        _workspace.Dispose();
        _workspace = null;
        CurrentSession.End();
        ShowLogin();
    }

    private void WorkspaceClosed(object? sender, FormClosedEventArgs e)
    {
        if (_workspace is null) return;
        _workspace.FormClosed -= WorkspaceClosed;
        _workspace = null;
        CurrentSession.End();
        ExitThread();
    }
}
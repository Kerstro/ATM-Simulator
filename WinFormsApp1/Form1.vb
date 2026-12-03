Public Class Form1

    Private ReadOnly PINs() As String = {"1111", "2222", "3333"}
    Private Balances() As Decimal = {5000D, 8000D, 2500D}
    Private CurrentAccount As Integer = -1
    Private BalanceVisible As Boolean = False

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyColors()
        ShowLoginScreen()
    End Sub

    ' ---------- Colors ----------
    Private Sub ApplyColors()
        Me.BackColor = Color.AliceBlue

        lblWelcome.ForeColor = Color.Navy
        lblLogin.ForeColor = Color.SteelBlue
        lblAccountTitle.ForeColor = Color.Navy
        lblStatus.ForeColor = Color.DarkGreen

        txtPIN.BackColor = Color.White
        txtAmount.BackColor = Color.White
        txtBalance.BackColor = Color.LightYellow

        ColorButton(btnLogin, Color.RoyalBlue)
        ColorButton(btnDeposit, Color.SeaGreen)
        ColorButton(btnWithdraw, Color.Chocolate)
        ColorButton(btnCheckBalance, Color.RoyalBlue)
        ColorButton(btnLogout, Color.SlateGray)
        ColorButton(btnLoginExit, Color.Firebrick)
        ColorButton(btnAccountExit, Color.Firebrick)
    End Sub

    Private Sub ColorButton(target As Button, background As Color)
        target.BackColor = background
        target.ForeColor = Color.White
    End Sub

    ' ---------- Screen 1: Login ----------
    Private Sub ShowLoginScreen()
        CurrentAccount = -1
        txtPIN.Clear()
        pnlAccount.Visible = False
        pnlLogin.Visible = True
        Me.AcceptButton = btnLogin     ' Enter key clicks Login
        txtPIN.Select()
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim enteredPIN As String = txtPIN.Text.Trim()

        If enteredPIN = "" Then
            ShowWarning("Please enter your PIN.")
            txtPIN.Select()
            Exit Sub
        End If

        CurrentAccount = Array.IndexOf(PINs, enteredPIN)

        If CurrentAccount = -1 Then
            ShowError("Incorrect PIN. Please try again.")
            txtPIN.Clear()
            txtPIN.Select()
            Exit Sub
        End If

        ShowAccountScreen()
    End Sub

    ' ---------- Screen 2: Account ----------
    Private Sub ShowAccountScreen()
        pnlLogin.Visible = False
        pnlAccount.Visible = True
        Me.AcceptButton = Nothing
        lblAccountTitle.Text = "Account " & (CurrentAccount + 1).ToString()
        BalanceVisible = False         ' Balance is masked after every login
        FinishAction("Enter an amount, then click Withdraw or Deposit.")
    End Sub

    ' Each click unmasks or masks the balance
    Private Sub btnCheckBalance_Click(sender As Object, e As EventArgs) Handles btnCheckBalance.Click
        BalanceVisible = Not BalanceVisible
        DisplayBalance()
    End Sub

    Private Sub DisplayBalance()
        If BalanceVisible Then
            txtBalance.Text = "KSh " & Balances(CurrentAccount).ToString("N2")
            btnCheckBalance.Text = "Hide Balance"
        Else
            txtBalance.Text = "KSh ******"
            btnCheckBalance.Text = "Check Balance"
        End If
    End Sub

    Private Sub btnDeposit_Click(sender As Object, e As EventArgs) Handles btnDeposit.Click
        Dim amount As Decimal
        If Not ReadAmount(amount) Then Exit Sub

        Balances(CurrentAccount) += amount
        FinishAction("Deposit successful.")
    End Sub

    Private Sub btnWithdraw_Click(sender As Object, e As EventArgs) Handles btnWithdraw.Click
        Dim amount As Decimal
        If Not ReadAmount(amount) Then Exit Sub

        If amount > Balances(CurrentAccount) Then
            ShowError("Insufficient balance.")
            SelectAmount()
            Exit Sub
        End If

        Balances(CurrentAccount) -= amount
        FinishAction("Withdrawal successful.")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ShowLoginScreen()
    End Sub

    Private Sub ExitButtons_Click(sender As Object, e As EventArgs) Handles btnLoginExit.Click, btnAccountExit.Click
        Me.Close()
    End Sub

    ' ---------- Helpers ----------
    Private Function ReadAmount(ByRef amount As Decimal) As Boolean
        If txtAmount.Text.Trim() = "" Then
            ShowWarning("Please enter an amount.")
            SelectAmount()
            Return False
        End If

        If Not Decimal.TryParse(txtAmount.Text, amount) Then
            ShowError("Please enter a valid number.")
            SelectAmount()
            Return False
        End If

        If amount <= 0 Then
            ShowError("Amount must be greater than zero.")
            SelectAmount()
            Return False
        End If

        Return True
    End Function

    ' Refreshes the balance, shows a message and clears the amount box
    Private Sub FinishAction(message As String)
        DisplayBalance()
        lblStatus.Text = message
        txtAmount.Clear()
        txtAmount.Select()
    End Sub

    Private Sub SelectAmount()
        txtAmount.SelectAll()
        txtAmount.Select()
    End Sub

    Private Sub ShowWarning(message As String)
        MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    End Sub

    Private Sub ShowError(message As String)
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
    End Sub

End Class
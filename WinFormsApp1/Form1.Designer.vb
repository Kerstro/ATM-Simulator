<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pnlLogin = New Panel()
        lblWelcome = New Label()
        lblLogin = New Label()
        lblPIN = New Label()
        txtPIN = New TextBox()
        btnLogin = New Button()
        btnLoginExit = New Button()
        pnlAccount = New Panel()
        lblAccountTitle = New Label()
        lblBalance = New Label()
        txtBalance = New TextBox()
        btnCheckBalance = New Button()
        lblAmount = New Label()
        txtAmount = New TextBox()
        btnWithdraw = New Button()
        btnDeposit = New Button()
        lblStatus = New Label()
        btnLogout = New Button()
        btnAccountExit = New Button()
        pnlLogin.SuspendLayout()
        pnlAccount.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLogin
        ' 
        pnlLogin.Anchor = AnchorStyles.None
        pnlLogin.Controls.Add(lblWelcome)
        pnlLogin.Controls.Add(lblLogin)
        pnlLogin.Controls.Add(lblPIN)
        pnlLogin.Controls.Add(txtPIN)
        pnlLogin.Controls.Add(btnLogin)
        pnlLogin.Controls.Add(btnLoginExit)
        pnlLogin.Location = New Point(0, 0)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(798, 540)
        pnlLogin.TabIndex = 0
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
        lblWelcome.Location = New Point(0, 60)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(798, 65)
        lblWelcome.TabIndex = 3
        lblWelcome.Text = "Welcome"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLogin
        ' 
        lblLogin.Font = New Font("Segoe UI", 14.0F)
        lblLogin.Location = New Point(0, 135)
        lblLogin.Name = "lblLogin"
        lblLogin.Size = New Size(798, 45)
        lblLogin.TabIndex = 4
        lblLogin.Text = "Login"
        lblLogin.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblPIN
        ' 
        lblPIN.Location = New Point(180, 230)
        lblPIN.Name = "lblPIN"
        lblPIN.Size = New Size(110, 31)
        lblPIN.TabIndex = 5
        lblPIN.Text = "PIN:"
        lblPIN.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' txtPIN
        ' 
        txtPIN.Location = New Point(300, 230)
        txtPIN.MaxLength = 4
        txtPIN.Name = "txtPIN"
        txtPIN.Size = New Size(265, 31)
        txtPIN.TabIndex = 0
        txtPIN.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.Location = New Point(300, 295)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(125, 45)
        btnLogin.TabIndex = 1
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = True
        ' 
        ' btnLoginExit
        ' 
        btnLoginExit.Location = New Point(440, 295)
        btnLoginExit.Name = "btnLoginExit"
        btnLoginExit.Size = New Size(125, 45)
        btnLoginExit.TabIndex = 2
        btnLoginExit.Text = "Exit"
        btnLoginExit.UseVisualStyleBackColor = True
        ' 
        ' pnlAccount
        ' 
        pnlAccount.Anchor = AnchorStyles.None
        pnlAccount.Controls.Add(lblAccountTitle)
        pnlAccount.Controls.Add(lblBalance)
        pnlAccount.Controls.Add(txtBalance)
        pnlAccount.Controls.Add(btnCheckBalance)
        pnlAccount.Controls.Add(lblAmount)
        pnlAccount.Controls.Add(txtAmount)
        pnlAccount.Controls.Add(btnWithdraw)
        pnlAccount.Controls.Add(btnDeposit)
        pnlAccount.Controls.Add(lblStatus)
        pnlAccount.Controls.Add(btnLogout)
        pnlAccount.Controls.Add(btnAccountExit)
        pnlAccount.Location = New Point(0, 0)
        pnlAccount.Name = "pnlAccount"
        pnlAccount.Size = New Size(798, 540)
        pnlAccount.TabIndex = 1
        ' 
        ' lblAccountTitle
        ' 
        lblAccountTitle.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        lblAccountTitle.Location = New Point(0, 50)
        lblAccountTitle.Name = "lblAccountTitle"
        lblAccountTitle.Size = New Size(798, 65)
        lblAccountTitle.TabIndex = 6
        lblAccountTitle.Text = "Account 1"
        lblAccountTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblBalance
        ' 
        lblBalance.Location = New Point(150, 150)
        lblBalance.Name = "lblBalance"
        lblBalance.Size = New Size(140, 31)
        lblBalance.TabIndex = 7
        lblBalance.Text = "Balance:"
        lblBalance.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' txtBalance
        ' 
        txtBalance.Location = New Point(300, 150)
        txtBalance.Name = "txtBalance"
        txtBalance.ReadOnly = True
        txtBalance.Size = New Size(265, 31)
        txtBalance.TabIndex = 5
        txtBalance.TabStop = False
        ' 
        ' btnCheckBalance
        ' 
        btnCheckBalance.Location = New Point(580, 143)
        btnCheckBalance.Name = "btnCheckBalance"
        btnCheckBalance.Size = New Size(180, 45)
        btnCheckBalance.TabIndex = 10
        btnCheckBalance.Text = "Check Balance"
        btnCheckBalance.UseVisualStyleBackColor = True
        ' 
        ' lblAmount
        ' 
        lblAmount.Location = New Point(150, 220)
        lblAmount.Name = "lblAmount"
        lblAmount.Size = New Size(140, 31)
        lblAmount.TabIndex = 8
        lblAmount.Text = "Amount:"
        lblAmount.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' txtAmount
        ' 
        txtAmount.Location = New Point(300, 220)
        txtAmount.Name = "txtAmount"
        txtAmount.Size = New Size(265, 31)
        txtAmount.TabIndex = 0
        ' 
        ' btnWithdraw
        ' 
        btnWithdraw.Location = New Point(300, 285)
        btnWithdraw.Name = "btnWithdraw"
        btnWithdraw.Size = New Size(125, 45)
        btnWithdraw.TabIndex = 1
        btnWithdraw.Text = "Withdraw"
        btnWithdraw.UseVisualStyleBackColor = True
        ' 
        ' btnDeposit
        ' 
        btnDeposit.Location = New Point(440, 285)
        btnDeposit.Name = "btnDeposit"
        btnDeposit.Size = New Size(125, 45)
        btnDeposit.TabIndex = 2
        btnDeposit.Text = "Deposit"
        btnDeposit.UseVisualStyleBackColor = True
        ' 
        ' lblStatus
        ' 
        lblStatus.Location = New Point(0, 350)
        lblStatus.Name = "lblStatus"
        lblStatus.Size = New Size(798, 40)
        lblStatus.TabIndex = 9
        lblStatus.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnLogout
        ' 
        btnLogout.Location = New Point(300, 420)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(125, 45)
        btnLogout.TabIndex = 3
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' btnAccountExit
        ' 
        btnAccountExit.Location = New Point(440, 420)
        btnAccountExit.Name = "btnAccountExit"
        btnAccountExit.Size = New Size(125, 45)
        btnAccountExit.TabIndex = 4
        btnAccountExit.Text = "Exit"
        btnAccountExit.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10.0F, 25.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(798, 540)
        Controls.Add(pnlLogin)
        Controls.Add(pnlAccount)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ATM Simulator"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        pnlAccount.ResumeLayout(False)
        pnlAccount.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblWelcome As Label
    Friend WithEvents lblLogin As Label
    Friend WithEvents lblPIN As Label
    Friend WithEvents txtPIN As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnLoginExit As Button
    Friend WithEvents pnlAccount As Panel
    Friend WithEvents lblAccountTitle As Label
    Friend WithEvents lblBalance As Label
    Friend WithEvents txtBalance As TextBox
    Friend WithEvents btnCheckBalance As Button
    Friend WithEvents lblAmount As Label
    Friend WithEvents txtAmount As TextBox
    Friend WithEvents btnWithdraw As Button
    Friend WithEvents btnDeposit As Button
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnAccountExit As Button

End Class
Imports System.ComponentModel
Imports System.IO

Namespace Dialogs

    ''' <summary>About this program: the version, links to the project, credits and licenses, laid out as in DISMTools.</summary>
    ''' <remarks>
    ''' It is always dark, like the splash screen and the about screen of DISMTools, so ThemeHelper does not color it. The
    ''' background is the drawing of the sign-in screen (Resources\LoginBackdrop.svg.gz) saved as a picture, twice the size
    ''' of the window for high DPI and plain behind the text
    ''' </remarks>
    Public Class AboutDialog

        Private Shared ReadOnly Loc As SectionLocalizer = LocalizationService.ForSection("AboutDialog")

        Private Shared ReadOnly TabColor As Color = Color.FromArgb(153, 153, 153)
        Private Shared ReadOnly SelectedTabColor As Color = Color.FromArgb(241, 241, 241)
        Private Shared ReadOnly HoverTabColor As Color = Color.FromArgb(77, 184, 255)

        Private Sub AboutDialog_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LocalizeControls()
            lblVersion.Text = Loc.Format("Version.Label", My.Application.Info.Version.ToString())
            lblCopyright.Text = My.Application.Info.Copyright
            Try
                ' Only a real date while Deterministic is off in the project: with it, the compiler puts a hash there
                lblBuildDate.Text = Loc.Format("BuiltMsbuild.Label", RetrieveLinkerTimestamp())
            Catch ex As IOException
                ' The program file was renamed or is not readable
                lblBuildDate.Visible = False
            End Try
            txtLicenses.Text = My.Resources.LicenseOverview
            WindowHelper.ToggleDarkTitleBar(Handle, True)
            ThemedNativeHelper.ApplyWindowTheme(txtLicenses.Handle, ThemedNativeHelper.DarkExplorerTheme)
            ShowTab(lnkCredits)
        End Sub

#Region "Credits and licenses"

        Private Sub Tab_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkCredits.LinkClicked, lnkLicenses.LinkClicked
            ShowTab(DirectCast(sender, LinkLabel))
        End Sub

        Private Sub ShowTab(tab As LinkLabel)
            tlpCredits.Visible = tab Is lnkCredits
            txtLicenses.Visible = tab Is lnkLicenses
            lnkCredits.LinkColor = If(tab Is lnkCredits, SelectedTabColor, TabColor)
            lnkLicenses.LinkColor = If(tab Is lnkLicenses, SelectedTabColor, TabColor)
        End Sub

        Private Sub Tab_MouseEnter(sender As Object, e As EventArgs) Handles lnkCredits.MouseEnter, lnkLicenses.MouseEnter
            Dim tab As LinkLabel = DirectCast(sender, LinkLabel)
            If tab.LinkColor = TabColor Then tab.LinkColor = HoverTabColor
        End Sub

        Private Sub Tab_MouseLeave(sender As Object, e As EventArgs) Handles lnkCredits.MouseLeave, lnkLicenses.MouseLeave
            Dim tab As LinkLabel = DirectCast(sender, LinkLabel)
            If tab.LinkColor = HoverTabColor Then tab.LinkColor = TabColor
        End Sub

#End Region

#Region "Links"

        Private Sub btnGitHub_Click(sender As Object, e As EventArgs) Handles btnGitHub.Click
            OpenLink("https://github.com/CodingWonders/SDSMAN")
        End Sub

        Private Sub btnWebsite_Click(sender As Object, e As EventArgs) Handles btnWebsite.Click
            OpenLink("https://codingwonders.github.io")
        End Sub

        Private Sub btnForum_Click(sender As Object, e As EventArgs) Handles btnForum.Click
            OpenLink("https://forums.mydigitallife.net/threads/discussion-dismtools.87263/")
        End Sub

        Private Sub btnDiscord_Click(sender As Object, e As EventArgs) Handles btnDiscord.Click
            OpenLink("https://discord.gg/5TxEmKXNwu")
        End Sub

        Private Sub lnkIcons8_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkIcons8.LinkClicked
            OpenLink("https://icons8.com")
        End Sub

        Private Sub lnkManagedDism_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkManagedDism.LinkClicked
            OpenLink("https://github.com/jeffkl/ManagedDism")
        End Sub

        Private Sub lnkJson_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs) Handles lnkJson.LinkClicked
            OpenLink("https://www.newtonsoft.com/json")
        End Sub

        Private Sub txtLicenses_LinkClicked(sender As Object, e As LinkClickedEventArgs) Handles txtLicenses.LinkClicked
            OpenLink(e.LinkText)
        End Sub

        Private Sub OpenLink(address As String)
            Try
                Process.Start(address)
            Catch ex As Win32Exception
                ThemedMessageBox.Show(Me, Loc.Format("CouldNotOpen.Label", address, ex.Message), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Sub

#End Region

        ''' <summary>Shows the texts of the designer in the language of the program (see the [AboutDialog] section of the language files).</summary>
        Private Sub LocalizeControls()
            Text = Loc("Form.Text")
            lblName.Text = Loc("lblName.Text")
            lblNameEnd.Text = Loc("lblNameEnd.Text")
            btnGitHub.AccessibleName = Loc("btnGitHub.AccessibleName")
            btnWebsite.AccessibleName = Loc("btnWebsite.AccessibleName")
            btnForum.AccessibleName = Loc("btnForum.AccessibleName")
            btnDiscord.AccessibleName = Loc("btnDiscord.AccessibleName")
            lnkCredits.Text = Loc("lnkCredits.Text")
            lnkLicenses.Text = Loc("lnkLicenses.Text")
            lblIntro.Text = Loc("lblIntro.Text")
            lblResources.Text = Loc("lblResources.Text")
            lblIcons.Text = Loc("lblIcons.Text")
            lblComponents.Text = Loc("lblComponents.Text")
            lnkManagedDism.Text = Loc("lnkManagedDism.Text")
            lnkJson.Text = Loc("lnkJson.Text")
            btnOK.Text = Loc("btnOK.Text")
            tipLinks.SetToolTip(btnGitHub, Loc("btnGitHub.AccessibleName"))
            tipLinks.SetToolTip(btnWebsite, Loc("btnWebsite.AccessibleName"))
            tipLinks.SetToolTip(btnForum, Loc("btnForum.AccessibleName"))
            tipLinks.SetToolTip(btnDiscord, Loc("btnDiscord.AccessibleName"))
        End Sub

    End Class

End Namespace

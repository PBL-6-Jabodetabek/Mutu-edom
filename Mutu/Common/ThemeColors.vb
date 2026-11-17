Imports System.Drawing

Namespace Common

    ''' <summary>
    ''' Token warna dan tipografi terpusat untuk seluruh form dan komponen custom Mutu (EDOM),
    ''' selaras dengan pedoman visual .agents/AGENTS.md dan desain Figma.
    ''' </summary>
    Public NotInheritable Class ThemeColors

        Private Sub New()
        End Sub

        ' Brand & Primary Indigo
        Public Shared ReadOnly PrimarySidebarIndigo As Color = Color.FromArgb(54, 60, 177)   ' #363CB1
        Public Shared ReadOnly BrandHeroIndigo As Color = Color.FromArgb(55, 48, 163)        ' #3730A3
        Public Shared ReadOnly BrandHeroBorder As Color = Color.FromArgb(49, 46, 129)        ' #312E81
        Public Shared ReadOnly BrandHeroDivider As Color = Color.FromArgb(67, 56, 202)       ' #4338CA
        Public Shared ReadOnly BrandHeroSubtitle As Color = Color.FromArgb(199, 210, 254)    ' #C7D2FE
        Public Shared ReadOnly BrandHeroMuted As Color = Color.FromArgb(165, 180, 252)       ' #A5B4FC

        Public Shared ReadOnly PrimaryIndigo As Color = Color.FromArgb(79, 70, 229)          ' #4F46E5
        Public Shared ReadOnly PrimaryIndigoHover As Color = Color.FromArgb(67, 56, 202)     ' #4338CA
        Public Shared ReadOnly PrimaryIndigoPressed As Color = Color.FromArgb(55, 48, 163)   ' #3730A3

        ' Surfaces & Slate Neutrals
        Public Shared ReadOnly SurfaceWhite As Color = Color.White                           ' #FFFFFF
        Public Shared ReadOnly PageBackground As Color = Color.FromArgb(248, 250, 252)       ' #F8FAFC
        Public Shared ReadOnly SubtleBackground As Color = Color.FromArgb(241, 245, 249)     ' #F1F5F9
        Public Shared ReadOnly BorderLight As Color = Color.FromArgb(226, 232, 240)          ' #E2E8F0
        Public Shared ReadOnly BorderInput As Color = Color.FromArgb(203, 213, 225)          ' #CBD5E1
        Public Shared ReadOnly DisabledSurface As Color = Color.FromArgb(148, 163, 184)      ' #94A3B8

        Public Shared ReadOnly TextHeading As Color = Color.FromArgb(15, 23, 42)             ' #0F172A
        Public Shared ReadOnly TextBody As Color = Color.FromArgb(51, 65, 85)                ' #334155
        Public Shared ReadOnly TextSecondary As Color = Color.FromArgb(71, 85, 105)          ' #475569
        Public Shared ReadOnly TextMuted As Color = Color.FromArgb(100, 116, 139)            ' #64748B

        ' Functional / Semantic Accents
        Public Shared ReadOnly EmeraldBase As Color = Color.FromArgb(16, 185, 129)           ' #10B981
        Public Shared ReadOnly EmeraldText As Color = Color.FromArgb(4, 120, 87)             ' #047857
        Public Shared ReadOnly EmeraldBg As Color = Color.FromArgb(236, 253, 245)            ' #ECFDF5

        Public Shared ReadOnly AmberAccent As Color = Color.FromArgb(245, 158, 11)           ' #F59E0B
        Public Shared ReadOnly AmberGold As Color = Color.FromArgb(251, 191, 36)             ' #FBBF24
        Public Shared ReadOnly AmberDark As Color = Color.FromArgb(217, 119, 6)              ' #D97706
        Public Shared ReadOnly AmberText As Color = Color.FromArgb(180, 83, 9)               ' #B45309
        Public Shared ReadOnly AmberBg As Color = Color.FromArgb(255, 251, 235)              ' #FFFBEB

        Public Shared ReadOnly RoseError As Color = Color.FromArgb(225, 29, 72)              ' #E11D48
        Public Shared ReadOnly RoseErrorText As Color = Color.FromArgb(190, 18, 60)          ' #BE123C
        Public Shared ReadOnly RoseErrorBg As Color = Color.FromArgb(254, 242, 242)          ' #FEF2F2

    End Class

End Namespace

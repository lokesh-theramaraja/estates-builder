VERSION 5.00
Begin VB.UserForm ReviewQueue
   Caption         =   "Purchase Order Variance Review"
   ClientHeight    =   4800
   ClientWidth     =   7800
   StartUpPosition =   1
   Begin VB.ListBox lstCases
      Height          =   2400
      Left            =   240
      TabIndex        =   0
      Top             =   360
      Width           =   7200
   End
   Begin VB.CommandButton cmdApprove
      Caption         =   "Approve"
      Left            =   5040
      TabIndex        =   1
      Top             =   3120
      Width           =   1200
   End
   Begin VB.CommandButton cmdHold
      Caption         =   "Hold"
      Left            =   6360
      TabIndex        =   2
      Top             =   3120
      Width           =   1080
   End
End
Attribute VB_Name = "ReviewQueue"
Option Explicit

Private Sub UserForm_Initialize()
    Me.Caption = "Purchase Order Variance Review"
    LoadOpenCases
End Sub

Private Sub cmdApprove_Click()
    If lstCases.ListIndex < 0 Then
        MsgBox "Select an exception before approval.", vbExclamation
        Exit Sub
    End If
    If Not CanApprove(CurrentRole(), CurrentCaseOwner(), CurrentReviewer(), CurrentVariance()) Then
        MsgBox "Approval authority or segregation check failed.", vbCritical
        Exit Sub
    End If
    SubmitDecision lstCases.Value, "APPROVED", "VARIANCE_REVIEWED"
    LoadOpenCases
End Sub

Private Sub cmdHold_Click()
    If lstCases.ListIndex < 0 Then Exit Sub
    SubmitDecision lstCases.Value, "HELD", "EVIDENCE_REQUIRED"
    LoadOpenCases
End Sub

       01  BILLING-OUTPUT.
           05 BILLING-REFERENCE      PIC X(24).
           05 BILLING-POLICY-ID      PIC X(16).
           05 BILLING-DUE-DATE       PIC 9(8).
           05 INSTALLMENT-NUMBER     PIC 99 COMP.
           05 INSTALLMENT-COUNT      PIC 99 COMP.
           05 PREMIUM-AMOUNT         PIC S9(11)V99 COMP-3.
           05 FEE-AMOUNT             PIC S9(7)V99 COMP-3.
           05 BILLING-STATUS         PIC X(10).
       01  BILLING-CONTROL.
           05 RUN-DATE               PIC 9(8).
           05 RUN-ID                 PIC X(20).
           05 INPUT-COUNT            PIC 9(9) COMP.
           05 OUTPUT-COUNT           PIC 9(9) COMP.
           05 CONTROL-TOTAL          PIC S9(15)V99 COMP-3.
           05 ERROR-COUNT            PIC 9(7) COMP.

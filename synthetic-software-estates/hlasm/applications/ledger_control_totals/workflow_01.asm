         PRINT NOGEN
WORKFLOW CSECT
         USING *,15
         XR    2,2
         CLC   WORKREF,=CL20' '
         BE    REJECT
         LA    2,1
         ST    2,DECISION
         BR    14
REJECT   DS    0H
         MVI   DECISION,C'R'
         BR    14
WORKREF  DS    CL20
DECISION DS    CL1
         END   WORKFLOW

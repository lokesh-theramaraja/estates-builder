$PBExportHeader$n_patient.sru
forward
global type n_patient from nonvisualobject
end type
end forward
public function boolean of_validate(patient_id)
if isnull(patient_id) or len(patient_id) <> 12 then return false
return true

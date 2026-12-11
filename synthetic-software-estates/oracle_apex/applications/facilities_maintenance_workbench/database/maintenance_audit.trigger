CREATE OR REPLACE TRIGGER maintenance_request_audit
AFTER INSERT OR UPDATE OF request_state, assigned_to, priority_score
ON maintenance_request
FOR EACH ROW
BEGIN
  IF INSERTING THEN
    INSERT INTO maintenance_audit
      (request_id, action_code, prior_state, new_state, actor_id, recorded_at)
    VALUES
      (:NEW.request_id, 'CREATED', NULL, :NEW.request_state,
       COALESCE(SYS_CONTEXT('APEX$SESSION', 'APP_USER'), USER), SYSTIMESTAMP);
  ELSIF UPDATING THEN
    IF :OLD.request_state <> :NEW.request_state
       OR NVL(:OLD.assigned_to, '-') <> NVL(:NEW.assigned_to, '-')
       OR NVL(:OLD.priority_score, -1) <> NVL(:NEW.priority_score, -1) THEN
      INSERT INTO maintenance_audit
        (request_id, action_code, prior_state, new_state, actor_id, recorded_at)
      VALUES
        (:NEW.request_id, 'UPDATED', :OLD.request_state, :NEW.request_state,
         COALESCE(SYS_CONTEXT('APEX$SESSION', 'APP_USER'), USER), SYSTIMESTAMP);
    END IF;
  END IF;
END;
/

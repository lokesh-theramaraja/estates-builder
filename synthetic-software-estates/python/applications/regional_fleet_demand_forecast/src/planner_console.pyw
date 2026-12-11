import tkinter as tk
from tkinter import ttk

class PlannerConsole:
    def __init__(self, root, service):
        self.root = root
        self.service = service
        self.root.title("Regional Capacity Planner")
        self.lane = tk.StringVar()
        self.status = tk.StringVar(value="Select a lane to load its latest forecast")
        ttk.Label(root, text="Lane identifier").grid(row=0, column=0, sticky="w")
        ttk.Entry(root, textvariable=self.lane).grid(row=0, column=1, sticky="ew")
        ttk.Button(root, text="Load forecast", command=self.load).grid(row=1, column=0)
        ttk.Button(root, text="Save override", command=self.save).grid(row=1, column=1)
        ttk.Label(root, textvariable=self.status, wraplength=420).grid(row=2, column=0, columnspan=2)
        root.columnconfigure(1, weight=1)

    def load(self):
        lane = self.lane.get().strip()
        if not lane:
            self.status.set("A lane identifier is required")
            return
        forecast = self.service.latest_for_lane(lane)
        self.status.set(f"Forecast {forecast.run_id}: {forecast.capacity} units; "
                        f"confidence {forecast.confidence:.1%}")

    def save(self):
        lane = self.lane.get().strip()
        if not lane:
            self.status.set("A lane identifier is required")
            return
        try:
            self.service.record_override(lane, actor="planner-console")
            self.status.set("Override recorded with audit reason")
        except ValueError as error:
            self.status.set(str(error))

if __name__ == "__main__":
    root = tk.Tk()
    root.mainloop()

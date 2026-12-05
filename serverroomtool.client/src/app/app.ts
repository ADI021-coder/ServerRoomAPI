import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { RackService, Rack } from './Services/rack.services';
import { ServerService, Server } from './Services/server.services';
import { SensorService, Sensor } from './Services/sensor.services';
import { ChangeDetectionStrategy } from '@angular/compiler';



@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {

  constructor(
    private rackService: RackService,
    private serverService: ServerService,
    private sensorService: SensorService
  ) {}

  activeTab: 'racks' | 'sensors' | 'servers' = 'racks';

  racks: Rack[] = [];
  servers: Server[] = [];
  sensors: Sensor[] = [];

  loading = true;
  errorMessage = '';

  editingRackId: string | null = null;
  rackForm = {
    name: '',
    location: ''
  };

  editingSensorId: string | null = null;
  sensorForm = {
    serverId: '',
    name: '',
    type: 'Temperature',
    threshold: 27,
    value: 0
  };

  editingServerId: string | null = null;
  serverForm = {
    name: '',
    rackId: ''
  };

  // Load data when the dashboard starts
  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.loading = true;
    this.errorMessage = '';

    this.rackService.getRacks().subscribe({
      next: data => {
        this.racks = data;
      },
      error: error => {
        this.errorMessage = 'Could not load racks.';
        console.error(error);
      }
    });

    this.serverService.getServers().subscribe({
      next: data => {
        this.servers = data;
      },
      error: error => {
        this.errorMessage = 'Could not load servers.';
        console.error(error);
      }
    });

    this.sensorService.getSensors().subscribe({
      next: data => {
        this.sensors = data;
        this.loading = false;
      },
      error: error => {
        this.errorMessage = 'Could not load sensors.';
        this.loading = false;
        console.error(error);
      }
    });
  }

  // ---------------- RACK CRUD ----------------

  saveRack(): void {
    if (!this.rackForm.name.trim() || !this.rackForm.location.trim()) {
      return;
    }

    const rackData = {
      name: this.rackForm.name,
      location: this.rackForm.location
    };

    if (this.editingRackId !== null) {
      this.rackService.updateRack(this.editingRackId, rackData).subscribe({
        next: () => {
          this.loadData();
          this.resetRackForm();
        },
        error: error => {
          this.errorMessage = 'Could not update rack.';
          console.error(error);
        }
      });
    } else {
      this.rackService.createRack(rackData).subscribe({
        next: () => {
          this.loadData();
          this.resetRackForm();
        },
        error: error => {
          this.errorMessage = 'Could not create rack.';
          console.error(error);
        }
      });
    }
  }

  editRack(rack: Rack): void {
    this.editingRackId = rack.id;
    this.rackForm = {
      name: rack.name,
      location: rack.location ?? ''
    };
  }

  deleteRack(id: string): void {
    if (!confirm('Delete this rack?')) return;

    this.rackService.deleteRack(id).subscribe({
      next: () => {
        this.loadData();
        if (this.editingRackId === id) this.resetRackForm();
      },
      error: error => {
        this.errorMessage = 'Could not delete rack.';
        console.error(error);
      }
    });
  }

  resetRackForm(): void {
    this.editingRackId = null;
    this.rackForm = { name: '', location: '' };
  }

  // Derived rack information - not stored in the database

  getRackPower(rackId: string): number {
    return this.sensors
      .filter(sensor => {
        const server = this.servers.find(s => s.id === sensor.serverId);
        return server?.rackId === rackId && sensor.type === 'Power';
      })
      .reduce((total, sensor) => total + (sensor.value ?? 0), 0);
  }

  getRackStatus(rackId: string): 'Online' | 'Maintenance' {
    const hasExceededThreshold = this.sensors.some(sensor => {
      const server = this.servers.find(s => s.id === sensor.serverId);

      return server?.rackId === rackId &&
        sensor.value !== null &&
        sensor.threshold !== null &&
        sensor.value > sensor.threshold;
    });

    return hasExceededThreshold ? 'Maintenance' : 'Online';
  }

  // ---------------- SENSOR CRUD ----------------

  saveSensor(): void {
    if (!this.sensorForm.name.trim() || !this.sensorForm.serverId) {
      return;
    }

    const unit = this.getUnit(this.sensorForm.type);

    const sensorData = {
      name: this.sensorForm.name,
      type: this.sensorForm.type,
      value: this.sensorForm.value,
      unit: unit,
      threshold: this.sensorForm.threshold,
      serverId: this.sensorForm.serverId
    };

    if (this.editingSensorId !== null) {
      this.sensorService.updateSensor(this.editingSensorId, sensorData).subscribe({
        next: () => {
          this.loadData();
          this.resetSensorForm();
        },
        error: error => {
          this.errorMessage = 'Could not update sensor.';
          console.error(error);
        }
      });
    } else {
      this.sensorService.createSensor(sensorData).subscribe({
        next: () => {
          this.loadData();
          this.resetSensorForm();
        },
        error: error => {
          this.errorMessage = 'Could not create sensor.';
          console.error(error);
        }
      });
    }
  }

  editSensor(sensor: Sensor): void {
    this.editingSensorId = sensor.id;

    this.sensorForm = {
      serverId: sensor.serverId,
      name: sensor.name,
      type: sensor.type,
      threshold: sensor.threshold ?? 0,
      value: sensor.value ?? 0
    };
  }

  deleteSensor(id: string): void {
    if (!confirm('Delete this sensor?')) return;

    this.sensorService.deleteSensor(id).subscribe({
      next: () => {
        this.loadData();
        if (this.editingSensorId === id) this.resetSensorForm();
      },
      error: error => {
        this.errorMessage = 'Could not delete sensor.';
        console.error(error);
      }
    });
  }

  resetSensorForm(): void {
    this.editingSensorId = null;

    this.sensorForm = {
      serverId: this.servers[0]?.id ?? '',
      name: '',
      type: 'Temperature',
      threshold: 27,
      value: 0
    };
  }

  private getUnit(type: string): string {
    if (type === 'Temperature') return '°C';
    if (type === 'Humidity') return '%';
    return 'kW';
  }

  getRackName(serverId: string): string {
    const server = this.servers.find(s => s.id === serverId);
    const rack = this.racks.find(r => r.id === server?.rackId);

    return rack?.name ?? 'Unknown rack';
  }

  getServerName(serverId: string): string {
    return this.servers.find(s => s.id === serverId)?.name ?? 'Unknown server';
  }

  // ---------------- SERVER CRUD ----------------

  saveServer(): void {
  if (!this.serverForm.name.trim() || !this.serverForm.rackId) {
    return;
  }

  const serverData = {
    name: this.serverForm.name,
    rackId: this.serverForm.rackId
  };

  if (this.editingServerId !== null) {
    this.serverService.updateServer(this.editingServerId, serverData).subscribe({
      next: () => {
        this.loadData();
        this.resetServerForm();
      },
      error: error => {
        this.errorMessage = 'Could not update server.';
        console.error(error);
      }
    });
  } else {
    this.serverService.createServer(serverData).subscribe({
      next: () => {
        this.loadData();
        this.resetServerForm();
      },
      error: error => {
        this.errorMessage = 'Could not create server.';
        console.error(error);
      }
    });
  }
}

editServer(server: Server): void {
  this.editingServerId = server.id;

  this.serverForm = {
    name: server.name,
    rackId: server.rackId
  };
}

deleteServer(id: string): void {
  if (!confirm('Delete this server?')) return;

  this.serverService.deleteServer(id).subscribe({
    next: () => {
      this.loadData();

      if (this.editingServerId === id) {
        this.resetServerForm();
      }
    },
    error: error => {
      this.errorMessage = 'Could not delete server.';
      console.error(error);
    }
  });
}

resetServerForm(): void {
  this.editingServerId = null;

  this.serverForm = {
    name: '',
    rackId: this.racks[0]?.id ?? ''
  };
}
getRackNameForServer(rackId: string): string {
  return this.racks.find(r => r.id === rackId)?.name ?? 'Unknown rack';
}

}

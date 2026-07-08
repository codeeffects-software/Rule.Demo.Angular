import { Component, Input, Output, EventEmitter, OnChanges } from '@angular/core';
import { Patient, Visit } from '../models';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-test-form',
  templateUrl: './test-form.component.html',
  standalone: false
})
export class TestFormComponent
{

  @Input() isEvaluating = false;
  @Input() patient: Patient = new Patient();
  @Output() submitForm = new EventEmitter<Patient>();
  @Output() evaluate = new EventEmitter<Patient>();

  //isEvaluating = false;

  physitians = [
    { id: 0, name: 'Physician...' },
    { id: 1, name: 'John Smith' },
    { id: 2, name: 'Anna Taylor' },
    { id: 3, name: 'Robert Brown' },
    { id: 4, name: 'Stephen Lee' },
    { id: 5, name: 'Joe Wilson' },
    { id: 6, name: 'Samuel Thompson' }
  ];

  visitDate = '';
  visitDoctorId = 0;
  showPlaceholder = true;

  handleSubmit(): void
  {
    //this.isEvaluating = true;
    //try
    //{
      this.submitForm.emit(this.patient);
    //} finally
    //{
      //this.isEvaluating = false;
    //}
  }

  addVisit(): void
  {
    if (!this.visitDate || this.visitDoctorId === 0)
    {
      alert('Please select a date and a physician.');
      return;
    }

    const visit: Visit = {
      date: new Date(this.visitDate),
      physicianID: this.visitDoctorId
    };

    this.patient.visits ??= [];
    this.patient.visits.push(visit);

    this.visitDate = '';
    this.visitDoctorId = 0;
  }

  removeVisit(index: number): void
  {
    this.patient.visits?.splice(index, 1);
  }

  getPhysicianName(id: number): string
  {
    return this.physitians.find(p => p.id === id)?.name ?? '';
  }
}

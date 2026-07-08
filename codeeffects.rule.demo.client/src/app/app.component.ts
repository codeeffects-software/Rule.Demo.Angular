//import { HttpClient } from '@angular/common/http';
//import { Component, OnInit } from '@angular/core';

//interface WeatherForecast {
//  date: string;
//  temperatureC: number;
//  temperatureF: number;
//  summary: string;
//}

//@Component({
//  selector: 'app-root',
//  templateUrl: './app.component.html',
//  standalone: false,
//  styleUrl: './app.component.css'
//})
//export class AppComponent implements OnInit {
//  public forecasts: WeatherForecast[] = [];

//  constructor(private http: HttpClient) {}

//  ngOnInit() {
//    this.getForecasts();
//  }

//  getForecasts() {
//    this.http.get<WeatherForecast[]>('/weatherforecast').subscribe(
//      (result) => {
//        this.forecasts = result;
//      },
//      (error) => {
//        console.error(error);
//      }
//    );
//  }

//  title = 'codeeffects.rule.demo.client';
//}
import { Component, ViewChild } from '@angular/core';
import { EditorComponent } from '../editor/editor.component';
import { Patient, EvaluationResult, EvaluationRequest, Visit } from '../models';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  standalone: false,
  styleUrls: ['./app.component.css']
})
export class AppComponent
{

  @ViewChild(EditorComponent)
  editor!: EditorComponent;

  evaluationResult: EvaluationResult = {
    isRuleEmpty: false,
    isRuleValid: true,
    patient: new Patient()
  };

  constructor(private http: HttpClient)
  {
    console.log(`App is running`);
  }

  isEvaluating = false;

  async evaluate(patient: Patient): Promise<void>
  {
    this.isEvaluating = true;
    const rule = this.editor?.getRule() ?? '';
    const request: EvaluationRequest = {
      patient,
      editorData: rule
    };

    console.log('Evaluation request:', request);

    try
    {
      const result = await this.http
        .post<EvaluationResult>('api/editor/evaluate', request)
        .toPromise();

      if (result?.patient?.visits)
      {
        result.patient.visits = result.patient.visits.map((v: Visit) => ({
          date: new Date(v.date),
          physicianID: v.physicianID
        }));
      }

      this.evaluationResult = result!;
    } catch (err: any)
    {
      alert(`Error: ${err.error || err.message}`);
    }
    finally
    {
      this.isEvaluating = false;
    }
  }
}

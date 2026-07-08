import
{
	Component,
	Input,
	OnInit,
	OnDestroy,
	OnChanges,
	SimpleChanges
} from '@angular/core';
import { ActionResult, EditorSettings } from '../models';
import { $rule } from 'codeeffects';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

@Component({
	selector: 'app-editor',
	templateUrl: './editor.component.html',
	standalone: false
})
export class EditorComponent implements OnInit, OnDestroy, OnChanges
{

	@Input() evaluationResult?: ActionResult;

	private editorRef: $rule.Control | null = null;
	private ruleControlRef: $rule.Control | null = null;
	private gid = 0;

	localResult?: ActionResult;

	constructor(private http: HttpClient) { }

	/** Equivalent of useImperativeHandle */
	getRule(): string
	{
		return this.editorRef?.extract() ?? 'RULE';
	}

	ngOnInit(): void
	{
		this.gid++;
		const currentId = this.gid;
		this.loadEditor(currentId);
	}

	ngOnChanges(changes: SimpleChanges): void
	{
		if (changes['evaluationResult'])
		{
			if (
				this.evaluationResult &&
				this.ruleControlRef &&
				!this.evaluationResult.isRuleValid &&
				this.evaluationResult.clientInvalidData
			)
			{
				this.ruleControlRef.loadInvalids(
					this.evaluationResult.clientInvalidData
				);
			}
			this.localResult = this.evaluationResult;
		}
	}

	ngOnDestroy(): void
	{
		if (this.ruleControlRef)
		{
			this.ruleControlRef.dispose();
			$rule.Context.removeControl('divRuleEditor');
			this.ruleControlRef = null;
		}

		if (this.editorRef)
		{
			this.editorRef.clear();
			this.editorRef.dispose();
			this.editorRef = null;
		}
	}

	private async loadEditor(id: number): Promise<void>
	{
		try
		{
			const settings = await this.http
				.get<EditorSettings>('/api/editor?' + id)
				.toPromise();

			if (this.ruleControlRef) return;

			const editor = $rule.init(settings!.initialSettings);
			this.editorRef = editor;
			this.ruleControlRef = editor;

			editor.clear();
			//editor.setClientActions(
			editor.setCallbacks(
				this.loadRule.bind(this),
				this.deleteRule.bind(this),
				this.saveRule.bind(this),
				this.notify.bind(this)
			);
			editor.loadSettings(settings!.sourceData);

		} catch (err)
		{
			console.error(err);
		}
	}

	async loadRule(ruleId: string): Promise<void>
	{
		try
		{
			const result = await this.http
				.get<ActionResult>('api/editor/' + ruleId)
				.toPromise();

			if (this.editorRef && result?.output)
			{
				this.editorRef.loadRule(result.output);
			}
			this.localResult = result!;
		} catch (err: any)
		{
			alert(`Error: ${err.error || err.message}`);
		}
	}

	async deleteRule(ruleId: string): Promise<void>
	{
		try
		{
			const result = await this.http
				.delete<ActionResult>('api/editor/' + ruleId)
				.toPromise();

			this.localResult = result!;
			this.editorRef?.deleted(this.editorRef.getRuleId());
			this.editorRef?.clear();

		} catch (err: any)
		{
			alert(`Error: ${err.error || err.message}`);
		}
	}

	async saveRule(): Promise<void>
	{
		try
		{
			const headers = new HttpHeaders({ 'Content-Type': 'application/json' });

			//const result = await this.http
			//  .post<ActionResult>('api/editor', ruleData)
			//  .toPromise();
			const result = await lastValueFrom(
				this.http.post<ActionResult>('api/editor', JSON.stringify(this.ruleControlRef?.extract()), { headers })
			);

			this.localResult = result!;
			if (result?.isRuleValid)
			{
				this.editorRef?.saved(result.output ?? '');
			}
		} catch (err: any)
		{
			alert(`Error: ${err.error || err.message}`);
		}
	}

	async notify(message: string, type: string): Promise<void>
	{
		alert(`Notification: ${message} (type: ${type})`);
	}
}

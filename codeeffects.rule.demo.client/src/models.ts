export interface EditorSettings {
	initialSettings: string; //This is used to initialize an editor and includes the editor Id among other things.
	sourceData: string;
}

export interface ActionResult
{
	isRuleEmpty: boolean;
	isRuleValid: boolean;
	output?: string;
	clientInvalidData?: string;
	errorMessage?: string;
}

export interface EvaluationResult extends ActionResult
{
	patient: Patient;
}

export interface EvaluationRequest
{
	patient: Patient;
	editorData: string;
}

export interface Visit {
	date: Date;
	physicianID: number;
}

export interface HomeAddress {
	street: string | null;
	street2: string | null;
	city: string | null;
	zip: string | null;
	state: string | null;
}

export class Patient {
	firstName?: string | null = null;
	lastName?: string | null = null;
	phone?: string | null = null;
	email?: string | null = null;
	gender: string = "Unknown";
	dOB?: Date | null = null;
	home: HomeAddress = {
		street: null,
		street2: null,
		city: null,
		zip: null,
		state: "Unknown"
	};
	pulse: number | null = null;
	temperature: number | null = null;
	weight: number | null = null;
	smoker: boolean = false;
	highPressure: boolean = false;
	visits: Visit[] | null = [];
}

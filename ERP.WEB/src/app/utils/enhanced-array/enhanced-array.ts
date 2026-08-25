interface Array<T> {
	hasDuplicatValues(propertyName?: string, skipEmptyValue?: boolean): boolean;
	getSum(propertyName: string): number;
	includesPropertyValue(propertyName: string, value: any): boolean;
	toCommaSeparatedString(withSpace?: boolean, propertyName?: string): string;
	distinct(propertyName?: string): T[];
	groupBy(propertyName: string): {};
	sortBy(propertyName?: string): T[];
}

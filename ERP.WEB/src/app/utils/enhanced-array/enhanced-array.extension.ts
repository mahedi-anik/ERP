import './enhanced-array';

Array.prototype.hasDuplicatValues = function <T>(this: T[], propertyName: string | null = null, skipEmptyValue: boolean = true): boolean {
	let array = this;
	if (propertyName != null) {
		array = array.map((m: any) => m[propertyName]).filter(f => f != null && (!skipEmptyValue || (skipEmptyValue && f !== '')));
	}
	return array.filter((item, index) => array.indexOf(item) !== index).length > 0;
};

Array.prototype.getSum = function <T>(this: T[], propertyName: string): number {
	const array = this;
	return array.reduce((sum, current: any) => sum + current[propertyName], 0);
};

Array.prototype.includesPropertyValue = function <T>(this: T[], propertyName: string, value: any): boolean {
	const array = this;
	return array.filter((f: any) => f[propertyName] === value).length > 0;
};

Array.prototype.toCommaSeparatedString = function <T>(this: T[], withSpace: boolean = false, propertyName: string | null = null): string {
	const array = this;
	return Array.prototype.map.call(array, (s: any) => (withSpace ? ' ' : '') + (propertyName ? s[propertyName] : s.toString())).toString().trim();
};

Array.prototype.distinct = function <T>(this: T[], propertyName: string | null = null): T[] {
	const array = this;
	if (!propertyName) { return array.filter((n, i) => array.indexOf(n) === i); }
	return array.filter((thing: any, i, arr) => arr.findIndex((t: any) => t[propertyName] === thing[propertyName]) === i);
};

Array.prototype.groupBy = function <T>(this: T[], propertyName: string): {} {
	const array = this;
	return array.reduce((result: any, currentValue: any) => {
		(result[currentValue[propertyName]] = result[currentValue[propertyName]] || []).push(
			currentValue
		);
		return result;
	}, {});
};

Array.prototype.sortBy = function <T>(this: T[], propertyName: string | null = null): T[] {
	const array = this;
	if (!propertyName) { return array.sort((a, b) => { return +a - +b }); }
	return array.sort((a: any, b: any) => { return +a[propertyName] - +b[propertyName] });
};

export function enumToNameValueCollection<T>(
    enumObj: T,
    descriptions?: Record<number, string>
): { name: string; value: number }[] {
    return Object.keys(enumObj as any)
        .filter(key => isNaN(Number(key))) // filter out reverse numeric mapping
        .map(key => {
            const numericValue = enumObj[key as keyof T] as unknown as number;
            return {
                name: descriptions?.[numericValue] ?? splitCamelCase(key),
                value: numericValue
            };
        });
}

export function splitCamelCase(str: string): string {
    return str.replace(/([a-z])([A-Z])/g, '$1 $2');
}
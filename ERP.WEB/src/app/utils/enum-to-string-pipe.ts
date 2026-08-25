import { Pipe, PipeTransform } from '@angular/core';
import { splitCamelCase } from './enum-NameValueCollection-helper';

@Pipe({
    name: 'enumToString'
})
export class EnumToStringPipe implements PipeTransform {
    transform(value: number, enumType: any): string {
        if (value == null || value == undefined) {
            return ''; // Return empty string for null or undefined values
        }

        const enumKey = Object.keys(enumType).find(key => enumType[key] === value);
        return enumKey ? splitCamelCase(enumKey) : value.toString(); // Return the enum name or the number if not found
    }
}

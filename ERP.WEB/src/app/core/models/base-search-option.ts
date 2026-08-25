
export class BaseSearchOption {
    Id: string = '';
    SearchTerm?: string;
    PageNo: number;
    PageSize: number;
    SortField: string;
    SortOrder: "asc" | "desc";
    constructor(sortField: string, sortOrder: "asc" | "desc") {
        this.PageNo = 1;
        this.PageSize = 10000;
        this.SortField = sortField;
        this.SortOrder = sortOrder
    }
}

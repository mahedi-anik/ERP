export class ActionGroupFilterModel {
	public DistributorId?: number;
	public BrandId?: number;
}
export declare interface IWFTransaction {
	onWFComponentLoaded(): void;
	onWFActionClicked(): void;
}
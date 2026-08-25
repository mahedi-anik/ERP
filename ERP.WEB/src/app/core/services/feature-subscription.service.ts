import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { ModuleResponse } from '../models/module.response';

@Injectable({
	providedIn: 'root',
})
export class FeatureSubscriptionService {
	flatPermissions: ModuleResponse[] = [];

	constructor(
		private router: Router,
		// private authService: AuthService
	) { }

	setModules(userModules: ModuleResponse[]) {
		this.flattenAllPermissions(userModules);
	}

	flattenAllPermissions(permissions: ModuleResponse[]) {
		this.flatPermissions = [];
		permissions.forEach(
			permission => {
				this.flatPermissions.push(this.flattenPermission(permission));
			}
		)
	}

	flattenPermission(permission: ModuleResponse) {
		if (permission.ChildModules != null) {
			permission.ChildModules.forEach(child => {
				this.flatPermissions.push(this.flattenPermission(child));
			});
		}
		return permission;
	}

	// getPermittedButtons = () => {
	// 	return new Observable<string[]>(observer => {
	// 		this.authService.currentUser
	// 			.subscribe(
	// 				user => {
	// 					this.flattenAllPermissions(user.UserModules);
	// 					const buttons = this.getButtonList(this.flatPermissions);
	// 					observer.next(buttons);
	// 					observer.complete();
	// 				}
	// 			);
	// 	});
	// }

	// getModuleType = () => {
	// 	return new Observable<ModuleTypeEnum>(observer => {
	// 		this.authService.currentUser
	// 			.subscribe(
	// 				user => {
	// 					const url = this.parseUrl(this.router.url);
	// 					this.flattenAllPermissions(user.UserModules);
	// 					const permission = this.flatPermissions.filter(f => f.Path === url)[0];
	// 					const moduleType = permission ? permission.ModuleType : null;
	// 					observer.next(moduleType);
	// 					observer.complete();
	// 				}
	// 			);
	// 	});
	// }

	hasFeaturePermission = (featureName: string) => {
		// return new Observable(observer => {
		// 	this.authService.currentUser
		// 		.subscribe(
		// 			user => {
		// 				this.flattenAllPermissions(user.UserModules);
		// 				const buttons = this.getButtonList(this.flatPermissions);
		// 				let matched = false;
		// 				if (buttons && buttons.length > 0) {
		// 					featureName = featureName.replace('btn', '').toLowerCase();
		// 					matched = buttons.filter(f => f.toLowerCase() === featureName).length > 0;
		// 				} else {
		// 					matched = false;
		// 				}
		// 				observer.next(matched);
		// 				observer.complete();
		// 			}
		// 		);
		// });
		return this.getFeatures().includes(featureName);
	}

	getFeatures(): string[] {
		const features: string[] = [];
		const flattenModules = (modules: any[]) => {
			for (let mod of modules) {
				if (mod.Features) features.push(...mod.Features);
				if (mod.ChildModules) flattenModules(mod.ChildModules);
			}
		};
		flattenModules(this.flatPermissions);
		return features;
	}

	hasUrlPermission = (actionName: string) => {
		var features = this.flatPermissions;
		var fullyQualifiedFeatureName = this.prepareFeatureFromUrl(actionName);

		return features.some(f => f.Path == fullyQualifiedFeatureName);
	}

	protected parseUrl(url : string) {
		const paramIndex = url.indexOf('?');
		if (paramIndex > -1) { url = url.substring(0, paramIndex); }
		return url;
	}

	protected getFeaturesFromUrl(permissions: any[]) {
		const url = this.parseUrl(this.router.url);
		const permission = permissions.filter(f => f.URL === url)[0];
		const buttons = permission; //permission.PermissionLevelNames : null;
		return buttons;
	}

	prepareFeatureFromUrl(actionName: string) {
		let url = this.parseUrl(this.router.url);
		if (actionName && actionName.length > 0) {
			url = url + `/${actionName}`;
		}

		return url;
	}
}

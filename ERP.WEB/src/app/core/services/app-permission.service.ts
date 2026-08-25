import { Observable } from 'rxjs';
import { Injectable } from '@angular/core';
import { Router } from '@angular/router';
import { ModuleResponse, ModuleTypeEnum } from '../models/module.response';
import { AuthService } from './auth.service';
import { CurrentUser } from '../models/currentUser';

@Injectable()
export class AppPermissionService {
	flatPermissions: ModuleResponse[] = [];

	constructor(
		private router: Router,
		private authService: AuthService
	) { }

	getPermittedButtons = () => {
		return new Observable<(string | undefined)[]>(observer => {
			this.authService.currentUser$
				.subscribe(
					(user: any) => {
						this.flattenAllPermissions(user?.UserModules ?? []);
						const buttons = this.getButtonList(this.flatPermissions);
						observer.next(buttons);
						observer.complete();
					}
				);
		});
	}

	getModuleType = () => {
		return new Observable<ModuleTypeEnum | null | undefined>(observer => {
			this.authService.currentUser$
				.subscribe(
					(user: any) => {
						const url = this.parseUrl(this.router.url);
						this.flattenAllPermissions(user?.UserModules ?? []);
						const permission = this.flatPermissions.filter(f => f.Path === url)[0];
						const moduleType = permission ? permission.ModuleType : null;
						observer.next(moduleType);
						observer.complete();
					}
				);
		});
	}

	doesButtonHasPermission = (buttonName: string) => {
		return new Observable(observer => {
			this.authService.currentUser$
				.subscribe(
					(user: any) => {
						this.flattenAllPermissions(user?.UserModules ?? []);
						const buttons = this.getButtonList(this.flatPermissions);
						let matched = false;
						if (buttons && buttons.length > 0) {
							buttonName = buttonName.replace('btn', '').toLowerCase();
							matched = buttons.filter(f => f?.toLowerCase() === buttonName).length > 0;
						} else {
							matched = false;
						}
						observer.next(matched);
						observer.complete();
					}
				);
		});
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

	protected parseUrl(url: string) {
		const paramIndex = url.indexOf('?');
		if (paramIndex > -1) { url = url.substring(0, paramIndex); }
		return url;
	}

	protected getButtonList(permissions: ModuleResponse[]) {
		const url = this.parseUrl(this.router.url);
		const permission = permissions.filter(f => f.Path === url)[0];
		const buttons = permission ? permission.Features.map(f => f.split('/').pop()) : [];
		return buttons;
	}
}

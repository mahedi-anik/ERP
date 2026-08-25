import { Routes } from '@angular/router';
import { SignIn } from './sign-in/sign-in';
import { SignUp } from './sign-up/sign-up';
import { ResetPw } from './reset-pw/reset-pw';
import { NewPw } from './new-pw/new-pw';
import { TwoFactor } from './two-factor/two-factor';
import { LockScreen } from './lock-screen/lock-screen';
import { SuccessMail } from './success-mail/success-mail';
import { LoginPin } from './login-pin/login-pin';
import { DeleteAccount } from './delete-account/delete-account';


export const BASIC_ROUTES: Routes = [
    {
        path: 'sign-in',
        component: SignIn,
        data: { title: "Sign In" },
    },
    {
        path: 'sign-up',
        component: SignUp,
        data: { title: "Create New Account" },
    },
    {
        path: 'reset-pw',
        component: ResetPw,
        data: { title: "Reset Password" },
    },
    {
        path: 'new-pw',
        component: NewPw,
        data: { title: "New Password" },
    },
    {
        path: 'two-factor',
        component: TwoFactor,
        data: { title: "Two Factor Authentication" },
    },
    {
        path: 'lock-screen',
        component: LockScreen,
        data: { title: "Lock Screen" },
    },
    {
        path: 'success-mail',
        component: SuccessMail,
        data: { title: "Success Mail" },
    },
    {
        path: 'login-pin',
        component: LoginPin,
        data: { title: "Login with Pin" },
    },
    {
        path: 'delete-account',
        component: DeleteAccount,
        data: { title: "Delete Account" },
    },
];

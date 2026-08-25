import { Routes } from '@angular/router'
import { Default } from './light/default'
import { DefaultDark } from './dark/default-dark'
import { Flat } from './light/flat'
import { FlatDark } from './dark/flat-dark'
import { Material } from './light/material'
import { MaterialDark } from './dark/material-dark'
import { Minimal } from './light/minimal'
import { MinimalDark } from './dark/minimal-dark'
import { Modern } from './light/modern'
import { ModernDark } from './dark/modern-dark'
import { Saas } from './light/saas'
import { SaasDark } from './dark/saas-dark'

export const THEMES_ROUTES: Routes = [
  {
    path: 'theme-default',
    component: Default,
    data: { title: 'Theme Default' },
  },
  {
    path: 'theme-default-dark',
    component: DefaultDark,
    data: { title: 'Theme Default Dark' },
  },
  {
    path: 'theme-flat',
    component: Flat,
    data: { title: 'Theme Flat' },
  },
  {
    path: 'theme-flat-dark',
    component: FlatDark,
    data: { title: 'Theme Flat Dark' },
  },
  {
    path: 'theme-material',
    component: Material,
    data: { title: 'Theme Material' },
  },
  {
    path: 'theme-material-dark',
    component: MaterialDark,
    data: { title: 'Theme Material Dark' },
  },
  {
    path: 'theme-minimal',
    component: Minimal,
    data: { title: 'Theme Minimal' },
  },
  {
    path: 'theme-minimal-dark',
    component: MinimalDark,
    data: { title: 'Theme Minimal Dark' },
  },
  {
    path: 'theme-modern',
    component: Modern,
    data: { title: 'Theme Modern' },
  },
  {
    path: 'theme-modern-dark',
    component: ModernDark,
    data: { title: 'Theme Modern Dark' },
  },
  {
    path: 'theme-saas',
    component: Saas,
    data: { title: 'Theme SaaS' },
  },
  {
    path: 'theme-saas-dark',
    component: SaasDark,
    data: { title: 'Theme SaaS Dark' },
  },
 
]

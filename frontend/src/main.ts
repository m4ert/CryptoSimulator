import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { AppComponent } from './app/app.component';

// Bootstrap the app with our configuration (includes Zoneless!)
bootstrapApplication(AppComponent, appConfig)
    .catch((err) => console.error('Bootstrap failed:', err));

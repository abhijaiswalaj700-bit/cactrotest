import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NewReleaseDialog } from './new-release-dialog';

describe('NewReleaseDialog', () => {
  let component: NewReleaseDialog;
  let fixture: ComponentFixture<NewReleaseDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NewReleaseDialog],
    }).compileComponents();

    fixture = TestBed.createComponent(NewReleaseDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

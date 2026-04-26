import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReleaseCheck } from './release-check';

describe('ReleaseCheck', () => {
  let component: ReleaseCheck;
  let fixture: ComponentFixture<ReleaseCheck>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReleaseCheck],
    }).compileComponents();

    fixture = TestBed.createComponent(ReleaseCheck);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
